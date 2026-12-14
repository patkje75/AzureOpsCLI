using AzureOpsCLI.Interfaces;
using AzureOpsCLI.Settings;
using AzureOpsCLI.Helpers;
using Spectre.Console;
using Spectre.Console.Cli;

namespace AzureOpsCLI.Commands.publicip
{
    public class PublicIPListSubscriptionCommand : AsyncCommand<ListCommandSettings>
    {
        private readonly IPublicIPService _publicIPService;
        private readonly ISubscritionService _subscriptionService;

        public PublicIPListSubscriptionCommand(IPublicIPService publicIPService, ISubscritionService subscriptionService)
        {
            _publicIPService = publicIPService;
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

                var publicIps = await AnsiConsole.Status()
                    .StartAsync("Fetching public IP addresses...", async ctx =>
                    {
                        return await _publicIPService.FetchPublicIPAddressesInSubscriptionAsync(subscriptionId);
                    });

                // Apply filter if specified
                if (!string.IsNullOrEmpty(settings.Filter))
                {
                    publicIps = publicIps.Where(p => p.PublicIPAddress.Data.Name.Contains(settings.Filter, StringComparison.OrdinalIgnoreCase)).ToList();
                }

                if (publicIps != null && publicIps.Any())
                {
                    var table = new Table();
                    table.AddColumn(new TableColumn("[bold]Name[/]").Width(30));
                    table.AddColumn(new TableColumn("[bold]Location[/]").Width(15));
                    table.AddColumn(new TableColumn("[bold]IP Address[/]").Width(16));
                    table.AddColumn(new TableColumn("[bold]Allocation[/]").Width(12));
                    table.AddColumn(new TableColumn("[bold]Status[/]").Width(12));
                    table.AddColumn(new TableColumn("[bold]Attached To[/]").Width(25));

                    foreach (var publicIp in publicIps)
                    {
                        var statusColor = publicIp.IsAttached ? "green" : "yellow";
                        var status = publicIp.IsAttached ? "Attached" : "Unattached";

                        table.AddRow(
                            $"[blue]{publicIp.PublicIPAddress.Data.Name}[/]",
                            publicIp.PublicIPAddress.Data.Location?.ToString() ?? "Unknown",
                            publicIp.PublicIPAddress.Data.IPAddress ?? "N/A",
                            publicIp.PublicIPAddress.Data.PublicIPAllocationMethod?.ToString() ?? "N/A",
                            $"[{statusColor}]{status}[/]",
                            publicIp.AttachedTo
                        );
                    }

                    AnsiConsole.Write(table);
                    AnsiConsole.MarkupLine($"\nTotal: [blue]{publicIps.Count}[/] public IP addresses, [yellow]{publicIps.Count(p => !p.IsAttached)}[/] unattached");

                    // Export if requested
                    if (!string.IsNullOrEmpty(settings.ExportFormat))
                    {
                        await ExportHelper.ExportDataAsync(
                            publicIps,
                            settings.ExportFormat,
                            "public-ip-addresses-subscription",
                            p => new[] { p.PublicIPAddress.Data.Name, p.PublicIPAddress.Data.Location?.ToString() ?? "Unknown", p.PublicIPAddress.Data.IPAddress ?? "N/A", p.IsAttached ? "Attached" : "Unattached", p.AttachedTo },
                            new[] { "Name", "Location", "IPAddress", "Status", "AttachedTo" },
                            p => new { Name = p.PublicIPAddress.Data.Name, Location = p.PublicIPAddress.Data.Location?.ToString() ?? "Unknown", IPAddress = p.PublicIPAddress.Data.IPAddress, IsAttached = p.IsAttached, AttachedTo = p.AttachedTo }
                        );
                    }
                }
                else
                {
                    AnsiConsole.MarkupLine("[yellow]No public IP addresses found in the selected subscription.[/]");
                }
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]Failed to fetch public IP addresses: {ex.Message}[/]");
                return -1;
            }

            return 0;
        }
    }
}
