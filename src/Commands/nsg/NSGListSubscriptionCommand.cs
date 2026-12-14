using AzureOpsCLI.Interfaces;
using AzureOpsCLI.Settings;
using AzureOpsCLI.Helpers;
using Spectre.Console;
using Spectre.Console.Cli;

namespace AzureOpsCLI.Commands.nsg
{
    public class NSGListSubscriptionCommand : AsyncCommand<ListCommandSettings>
    {
        private readonly INSGService _nsgService;
        private readonly ISubscritionService _subscriptionService;

        public NSGListSubscriptionCommand(INSGService nsgService, ISubscritionService subscriptionService)
        {
            _nsgService = nsgService;
            _subscriptionService = subscriptionService;
        }

        public override async Task<int> ExecuteAsync(CommandContext context, ListCommandSettings settings)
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

                var nsgs = await AnsiConsole.Status()
                    .StartAsync("Fetching network security groups...", async ctx =>
                    {
                        return await _nsgService.FetchNSGsInSubscriptionAsync(subscriptionId);
                    });

                // Apply filter if specified
                if (!string.IsNullOrEmpty(settings.Filter))
                {
                    nsgs = nsgs.Where(n => n.NetworkSecurityGroup.Data.Name.Contains(settings.Filter, StringComparison.OrdinalIgnoreCase)).ToList();
                }

                if (nsgs != null && nsgs.Any())
                {
                    var table = new Table();
                    table.AddColumn(new TableColumn("[bold]Name[/]").Width(30));
                    table.AddColumn(new TableColumn("[bold]Location[/]").Width(15));
                    table.AddColumn(new TableColumn("[bold]Rules[/]").Width(8));
                    table.AddColumn(new TableColumn("[bold]Risky Rules[/]").Width(14));

                    foreach (var nsg in nsgs)
                    {
                        var riskyCount = nsg.RiskyRules.Count;
                        var riskyColor = riskyCount > 0 ? "red" : "green";

                        table.AddRow(
                            $"[blue]{nsg.NetworkSecurityGroup.Data.Name}[/]",
                            nsg.NetworkSecurityGroup.Data.Location?.ToString() ?? "Unknown",
                            nsg.NetworkSecurityGroup.Data.SecurityRules.Count.ToString(),
                            $"[{riskyColor}]{riskyCount}[/]"
                        );
                    }

                    AnsiConsole.Write(table);
                    AnsiConsole.MarkupLine($"\nTotal: [blue]{nsgs.Count}[/] network security groups, [red]{nsgs.Count(n => n.HasRiskyRules)}[/] with risky rules");

                    // Export if requested
                    if (!string.IsNullOrEmpty(settings.ExportFormat))
                    {
                        await ExportHelper.ExportDataAsync(
                            nsgs,
                            settings.ExportFormat,
                            "network-security-groups-subscription",
                            n => new[] { n.NetworkSecurityGroup.Data.Name, n.NetworkSecurityGroup.Data.Location?.ToString() ?? "Unknown", n.NetworkSecurityGroup.Data.SecurityRules.Count.ToString(), n.RiskyRules.Count.ToString() },
                            new[] { "Name", "Location", "RuleCount", "RiskyRuleCount" },
                            n => new { Name = n.NetworkSecurityGroup.Data.Name, Location = n.NetworkSecurityGroup.Data.Location?.ToString() ?? "Unknown", RuleCount = n.NetworkSecurityGroup.Data.SecurityRules.Count, RiskyRuleCount = n.RiskyRules.Count }
                        );
                    }
                }
                else
                {
                    AnsiConsole.MarkupLine("[yellow]No network security groups found in the selected subscription.[/]");
                }
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]Failed to fetch network security groups: {ex.Message}[/]");
                return -1;
            }

            return 0;
        }
    }
}
