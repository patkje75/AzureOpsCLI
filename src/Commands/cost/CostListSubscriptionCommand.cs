using AzureOpsCLI.Interfaces;
using AzureOpsCLI.Settings;
using AzureOpsCLI.Helpers;
using Spectre.Console;
using Spectre.Console.Cli;

namespace AzureOpsCLI.Commands.cost
{
    public class CostListSubscriptionCommand : AsyncCommand<CostCommandSettings>
    {
        private readonly ICostService _costService;
        private readonly ISubscritionService _subscriptionService;

        public CostListSubscriptionCommand(ICostService costService, ISubscritionService subscriptionService)
        {
            _costService = costService;
            _subscriptionService = subscriptionService;
        }

        public override async Task<int> ExecuteAsync(CommandContext context, CostCommandSettings settings)
        {
            try
            {
                var subscriptionChoices = await _subscriptionService.FetchSubscriptionsAsync();
                var selectedSubscription = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("Select a [green]subscription[/]:")
                        .PageSize(10)
                        .MoreChoicesText("[grey](Move up and down to reveal more subscriptions)[/]")
                        .AddChoices(subscriptionChoices));

                string subscriptionId = selectedSubscription.Split('(').Last().TrimEnd(')');

                var items = await _costService.FetchCostByResourceGroupAsync(subscriptionId, settings.Days);

                // Apply filter if specified
                if (!string.IsNullOrEmpty(settings.Filter))
                {
                    items = items.Where(i => i.Name.Contains(settings.Filter, StringComparison.OrdinalIgnoreCase)).ToList();
                }

                if (items != null && items.Any())
                {
                    var table = new Table();
                    table.AddColumn(new TableColumn("[bold]Resource Group[/]").Width(35));
                    table.AddColumn(new TableColumn("[bold]Cost[/]").Width(15));
                    table.AddColumn(new TableColumn("[bold]Currency[/]").Width(10));

                    foreach (var item in items)
                    {
                        table.AddRow(
                            $"[blue]{item.Name}[/]",
                            item.Cost.ToString("N2"),
                            string.IsNullOrEmpty(item.Currency) ? "N/A" : item.Currency
                        );
                    }

                    AnsiConsole.Write(table);
                    AnsiConsole.MarkupLine($"\nTotal: [green]{items.Sum(i => i.Cost):N2}[/] across [blue]{items.Count}[/] resource groups over the last [blue]{settings.Days}[/] days");

                    var chart = new BarChart()
                        .Width(70)
                        .Label($"[bold]Cost by resource group (last {settings.Days} days)[/]")
                        .CenterLabel();

                    foreach (var item in items.Take(15))
                    {
                        chart.AddItem(item.Name, Math.Round(item.Cost, 2), Color.Blue);
                    }

                    AnsiConsole.WriteLine();
                    AnsiConsole.Write(chart);

                    // Export if requested
                    if (!string.IsNullOrEmpty(settings.ExportFormat))
                    {
                        await ExportHelper.ExportDataAsync(
                            items,
                            settings.ExportFormat,
                            "cost-by-resource-group",
                            i => new[] { i.Name, i.Cost.ToString("N2"), i.Currency },
                            new[] { "ResourceGroup", "Cost", "Currency" },
                            i => new { ResourceGroup = i.Name, Cost = i.Cost, i.Currency }
                        );
                    }
                }
                else
                {
                    AnsiConsole.MarkupLine("[yellow]No cost data found for the selected subscription.[/]");
                }
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]Failed to fetch cost data: {ex.Message}[/]");
                return -1;
            }

            return 0;
        }
    }
}
