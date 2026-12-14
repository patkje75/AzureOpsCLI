using Azure.Identity;
using Azure.ResourceManager;
using Azure.ResourceManager.CostManagement;
using Azure.ResourceManager.CostManagement.Models;
using AzureOpsCLI.Interfaces;
using AzureOpsCLI.Models;
using Spectre.Console;

namespace AzureOpsCLI.Services
{
    public class CostService : ICostService
    {
        private readonly ArmClient _armClient;

        public CostService()
        {
            _armClient = new ArmClient(new DefaultAzureCredential());
        }

        public async Task<List<CostItem>> FetchCostByResourceGroupAsync(string subscriptionId, int days)
        {
            var scope = new Azure.Core.ResourceIdentifier($"/subscriptions/{subscriptionId}");

            var result = await AnsiConsole.Status()
                .StartAsync("Querying cost data...", async ctx =>
                {
                    return await RunQueryAsync(scope, days, groupByResourceGroup: true);
                });

            return result == null
                ? new List<CostItem>()
                : ParseQueryResult(result, "ResourceGroupName").OrderByDescending(i => i.Cost).ToList();
        }

        public async Task<List<CostItem>> FetchCostBySubscriptionAsync(int days)
        {
            var items = new List<CostItem>();
            var failedSubscriptions = new List<string>();

            await AnsiConsole.Status()
                .StartAsync("Querying cost data across subscriptions...", async ctx =>
                {
                    await foreach (var subscription in _armClient.GetSubscriptions())
                    {
                        ctx.Status($"Querying cost for {subscription.Data.DisplayName}...");

                        try
                        {
                            var result = await RunQueryAsync(subscription.Id, days, groupByResourceGroup: false);
                            var parsed = result == null ? new List<CostItem>() : ParseQueryResult(result, groupingColumnName: null);
                            var total = parsed.FirstOrDefault();

                            items.Add(new CostItem
                            {
                                Name = subscription.Data.DisplayName,
                                Cost = total?.Cost ?? 0,
                                Currency = total?.Currency ?? string.Empty
                            });
                        }
                        catch
                        {
                            failedSubscriptions.Add(subscription.Data.DisplayName);
                        }
                    }
                });

            if (failedSubscriptions.Any())
            {
                AnsiConsole.MarkupLine($"[yellow]Could not query cost for: {string.Join(", ", failedSubscriptions)}[/]");
            }

            return items.OrderByDescending(i => i.Cost).ToList();
        }

        private async Task<QueryResult?> RunQueryAsync(Azure.Core.ResourceIdentifier scope, int days, bool groupByResourceGroup)
        {
            var to = DateTimeOffset.UtcNow.Date;
            var from = to.AddDays(-days);

            var dataset = new QueryDataset();
            dataset.Aggregation.Add("totalCost", new QueryAggregation("Cost", FunctionType.Sum));

            if (groupByResourceGroup)
            {
                dataset.Grouping.Add(new QueryGrouping(QueryColumnType.Dimension, "ResourceGroupName"));
            }

            var queryDefinition = new QueryDefinition(ExportType.ActualCost, TimeframeType.Custom, dataset)
            {
                TimePeriod = new QueryTimePeriod(from, to)
            };

            var response = await _armClient.UsageQueryAsync(scope, queryDefinition);
            return response?.Value;
        }

        private List<CostItem> ParseQueryResult(QueryResult result, string? groupingColumnName)
        {
            var items = new List<CostItem>();
            var columnNames = result.Columns.Select(c => c.Name).ToList();

            // The API names the aggregated column after the metric ("Cost"), not the dictionary key we register it under.
            var costIndex = columnNames.FindIndex(c => c.Equals("Cost", StringComparison.OrdinalIgnoreCase));
            var currencyIndex = columnNames.FindIndex(c => c.Equals("Currency", StringComparison.OrdinalIgnoreCase));
            var groupIndex = groupingColumnName == null
                ? -1
                : columnNames.FindIndex(c => c.Equals(groupingColumnName, StringComparison.OrdinalIgnoreCase));

            if (costIndex < 0)
            {
                return items;
            }

            foreach (var row in result.Rows)
            {
                try
                {
                    // The Cost column can be JSON null for rows not yet fully reconciled (e.g. very recent days).
                    var cost = row[costIndex].ToObjectFromJson<double?>() ?? 0;
                    var currency = currencyIndex >= 0 ? row[currencyIndex].ToObjectFromJson<string>() ?? string.Empty : string.Empty;
                    var name = groupIndex >= 0 ? row[groupIndex].ToObjectFromJson<string>() ?? "Unknown" : "Total";

                    items.Add(new CostItem
                    {
                        Name = name,
                        Cost = cost,
                        Currency = currency
                    });
                }
                catch
                {
                    // Skip a malformed row rather than losing the rest of the result set.
                }
            }

            return items;
        }
    }
}
