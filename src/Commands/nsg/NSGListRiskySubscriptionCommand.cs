using AzureOpsCLI.Interfaces;
using AzureOpsCLI.Settings;
using AzureOpsCLI.Helpers;
using Spectre.Console;
using Spectre.Console.Cli;

namespace AzureOpsCLI.Commands.nsg
{
    public class NSGListRiskySubscriptionCommand : AsyncCommand<ListCommandSettings>
    {
        private readonly INSGService _nsgService;
        private readonly ISubscritionService _subscriptionService;

        public NSGListRiskySubscriptionCommand(INSGService nsgService, ISubscritionService subscriptionService)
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
                    .StartAsync("Scanning network security groups for risky rules...", async ctx =>
                    {
                        return await _nsgService.FetchNSGsInSubscriptionAsync(subscriptionId);
                    });

                // Apply filter if specified
                if (!string.IsNullOrEmpty(settings.Filter))
                {
                    nsgs = nsgs.Where(n => n.NetworkSecurityGroup.Data.Name.Contains(settings.Filter, StringComparison.OrdinalIgnoreCase)).ToList();
                }

                var rows = nsgs
                    .Where(n => n.HasRiskyRules)
                    .SelectMany(n => n.RiskyRules.Select(r => (Nsg: n, Rule: r)))
                    .ToList();

                if (rows.Any())
                {
                    var table = new Table();
                    table.AddColumn(new TableColumn("[bold]NSG[/]").Width(25));
                    table.AddColumn(new TableColumn("[bold]Rule[/]").Width(18));
                    table.AddColumn(new TableColumn("[bold]Priority[/]").Width(8));
                    table.AddColumn(new TableColumn("[bold]Protocol[/]").Width(10));
                    table.AddColumn(new TableColumn("[bold]Source[/]").Width(14));
                    table.AddColumn(new TableColumn("[bold]Ports[/]").Width(10));
                    table.AddColumn(new TableColumn("[bold]Reason[/]").Width(30));

                    foreach (var (nsg, rule) in rows)
                    {
                        table.AddRow(
                            $"[blue]{nsg.NetworkSecurityGroup.Data.Name}[/]",
                            rule.RuleName,
                            rule.Priority?.ToString() ?? "N/A",
                            rule.Protocol,
                            rule.Source,
                            rule.DestinationPorts,
                            $"[red]{rule.Reason}[/]"
                        );
                    }

                    AnsiConsole.Write(table);
                    AnsiConsole.MarkupLine($"\nTotal: [red]{rows.Count}[/] risky rules across [blue]{rows.Select(r => r.Nsg.NetworkSecurityGroup.Data.Name).Distinct().Count()}[/] network security groups");

                    // Export if requested
                    if (!string.IsNullOrEmpty(settings.ExportFormat))
                    {
                        await ExportHelper.ExportDataAsync(
                            rows,
                            settings.ExportFormat,
                            "risky-nsg-rules-subscription",
                            r => new[] { r.Nsg.NetworkSecurityGroup.Data.Name, r.Rule.RuleName, r.Rule.Priority?.ToString() ?? "N/A", r.Rule.Protocol, r.Rule.Source, r.Rule.DestinationPorts, r.Rule.Reason },
                            new[] { "NSG", "Rule", "Priority", "Protocol", "Source", "Ports", "Reason" },
                            r => new { NSG = r.Nsg.NetworkSecurityGroup.Data.Name, Rule = r.Rule.RuleName, Priority = r.Rule.Priority, Protocol = r.Rule.Protocol, Source = r.Rule.Source, Ports = r.Rule.DestinationPorts, Reason = r.Rule.Reason }
                        );
                    }
                }
                else
                {
                    AnsiConsole.MarkupLine("[green]No risky rules found in the selected subscription.[/]");
                }
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]Failed to scan network security groups: {ex.Message}[/]");
                return -1;
            }

            return 0;
        }
    }
}
