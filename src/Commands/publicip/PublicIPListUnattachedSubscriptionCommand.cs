using AzureOpsCLI.Interfaces;
using AzureOpsCLI.Settings;
using AzureOpsCLI.Helpers;
using Spectre.Console;
using Spectre.Console.Cli;

namespace AzureOpsCLI.Commands.publicip
{
    public class PublicIPListUnattachedSubscriptionCommand : AsyncCommand<ListCommandSettings>
    {
        private readonly IPublicIPService _publicIPService;
        private readonly ISubscritionService _subscriptionService;

        public PublicIPListUnattachedSubscriptionCommand(IPublicIPService publicIPService, ISubscritionService subscriptionService)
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
                    .StartAsync("Fetching unattached public IP addresses...", async ctx =>
                    {
                        return await _publicIPService.FetchUnattachedPublicIPAddressesInSubscriptionAsync(subscriptionId);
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

                    foreach (var publicIp in publicIps)
                    {
                        table.AddRow(
                            $"[blue]{publicIp.PublicIPAddress.Data.Name}[/]",
                            publicIp.PublicIPAddress.Data.Location?.ToString() ?? "Unknown",
                            publicIp.PublicIPAddress.Data.IPAddress ?? "N/A",
                            publicIp.PublicIPAddress.Data.PublicIPAllocationMethod?.ToString() ?? "N/A",
                            "[yellow]Unattached[/]"
                        );
                    }

                    AnsiConsole.Write(table);
                    AnsiConsole.MarkupLine($"\nTotal: [yellow]{publicIps.Count}[/] unattached public IP addresses");

                    // Export if requested
                    if (!string.IsNullOrEmpty(settings.ExportFormat))
                    {
                        await ExportHelper.ExportDataAsync(
                            publicIps,
                            settings.ExportFormat,
                            "unattached-public-ip-addresses-subscription",
                            p => new[] { p.PublicIPAddress.Data.Name, p.PublicIPAddress.Data.Location?.ToString() ?? "Unknown", p.PublicIPAddress.Data.IPAddress ?? "N/A", p.PublicIPAddress.Data.PublicIPAllocationMethod?.ToString() ?? "N/A" },
                            new[] { "Name", "Location", "IPAddress", "Allocation" },
                            p => new { Name = p.PublicIPAddress.Data.Name, Location = p.PublicIPAddress.Data.Location?.ToString() ?? "Unknown", IPAddress = p.PublicIPAddress.Data.IPAddress, Allocation = p.PublicIPAddress.Data.PublicIPAllocationMethod?.ToString() }
                        );
                    }
                }
                else
                {
                    AnsiConsole.MarkupLine("[green]No unattached public IP addresses found in the selected subscription.[/]");
                }
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]Failed to fetch unattached public IP addresses: {ex.Message}[/]");
                return -1;
            }

            return 0;
        }
    }
}
