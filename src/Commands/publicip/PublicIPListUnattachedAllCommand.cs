using AzureOpsCLI.Interfaces;
using AzureOpsCLI.Settings;
using AzureOpsCLI.Helpers;
using Spectre.Console;
using Spectre.Console.Cli;

namespace AzureOpsCLI.Commands.publicip
{
    public class PublicIPListUnattachedAllCommand : AsyncCommand<ListCommandSettings>
    {
        private readonly IPublicIPService _publicIPService;

        public PublicIPListUnattachedAllCommand(IPublicIPService publicIPService)
        {
            _publicIPService = publicIPService;
        }

        public override async Task<int> ExecuteAsync(CommandContext context, ListCommandSettings settings)
        {
            try
            {
                var publicIps = await AnsiConsole.Status()
                    .StartAsync("Fetching unattached public IP addresses...", async ctx =>
                    {
                        return await _publicIPService.FetchUnattachedPublicIPAddressesAsync();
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
                    table.AddColumn(new TableColumn("[bold]Subscription[/]").Width(25));
                    table.AddColumn(new TableColumn("[bold]Location[/]").Width(15));
                    table.AddColumn(new TableColumn("[bold]IP Address[/]").Width(16));
                    table.AddColumn(new TableColumn("[bold]Allocation[/]").Width(12));
                    table.AddColumn(new TableColumn("[bold]Status[/]").Width(12));

                    foreach (var publicIp in publicIps)
                    {
                        table.AddRow(
                            $"[blue]{publicIp.PublicIPAddress.Data.Name}[/]",
                            publicIp.SubscriptionName,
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
                            "unattached-public-ip-addresses-all",
                            p => new[] { p.PublicIPAddress.Data.Name, p.SubscriptionName, p.PublicIPAddress.Data.Location?.ToString() ?? "Unknown", p.PublicIPAddress.Data.IPAddress ?? "N/A", p.PublicIPAddress.Data.PublicIPAllocationMethod?.ToString() ?? "N/A" },
                            new[] { "Name", "Subscription", "Location", "IPAddress", "Allocation" },
                            p => new { Name = p.PublicIPAddress.Data.Name, Subscription = p.SubscriptionName, Location = p.PublicIPAddress.Data.Location?.ToString() ?? "Unknown", IPAddress = p.PublicIPAddress.Data.IPAddress, Allocation = p.PublicIPAddress.Data.PublicIPAllocationMethod?.ToString() }
                        );
                    }
                }
                else
                {
                    AnsiConsole.MarkupLine("[green]No unattached public IP addresses found.[/]");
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
