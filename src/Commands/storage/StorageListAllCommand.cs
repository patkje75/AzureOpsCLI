using AzureOpsCLI.Interfaces;
using AzureOpsCLI.Settings;
using AzureOpsCLI.Helpers;
using Spectre.Console;
using Spectre.Console.Cli;

namespace AzureOpsCLI.Commands.storage
{
    public class StorageListAllCommand : AsyncCommand<ListCommandSettings>
    {
        private readonly IStorageService _storageService;

        public StorageListAllCommand(IStorageService storageService)
        {
            _storageService = storageService;
        }

        public override async Task<int> ExecuteAsync(CommandContext context, ListCommandSettings settings)
        {
            try
            {
                var storageAccounts = await _storageService.FetchAllStorageAccountsAsync();

                // Apply filter if specified
                if (!string.IsNullOrEmpty(settings.Filter))
                {
                    storageAccounts = storageAccounts.Where(s => s.StorageAccountResource.Data.Name.Contains(settings.Filter, StringComparison.OrdinalIgnoreCase)).ToList();
                }

                if (storageAccounts != null && storageAccounts.Any())
                {
                    var table = new Table();
                    table.AddColumn(new TableColumn("[bold]Name[/]").Width(30));
                    table.AddColumn(new TableColumn("[bold]Subscription[/]").Width(25));
                    table.AddColumn(new TableColumn("[bold]Location[/]").Width(15));
                    table.AddColumn(new TableColumn("[bold]SKU[/]").Width(15));
                    table.AddColumn(new TableColumn("[bold]Kind[/]").Width(15));
                    table.AddColumn(new TableColumn("[bold]Public Blob Access[/]").Width(18));
                    table.AddColumn(new TableColumn("[bold]HTTPS Only[/]").Width(12));

                    foreach (var storage in storageAccounts)
                    {
                        var data = storage.StorageAccountResource.Data;
                        var publicAccess = data.AllowBlobPublicAccess == true;
                        var publicAccessColor = publicAccess ? "red" : "green";
                        var publicAccessText = publicAccess ? "Enabled" : "Disabled";

                        var httpsOnly = data.EnableHttpsTrafficOnly != false;
                        var httpsColor = httpsOnly ? "green" : "red";
                        var httpsText = httpsOnly ? "Yes" : "No";

                        table.AddRow(
                            $"[blue]{data.Name}[/]",
                            storage.SubscriptionName,
                            data.Location.ToString(),
                            data.Sku?.Name.ToString() ?? "N/A",
                            data.Kind?.ToString() ?? "N/A",
                            $"[{publicAccessColor}]{publicAccessText}[/]",
                            $"[{httpsColor}]{httpsText}[/]"
                        );
                    }

                    AnsiConsole.Write(table);
                    AnsiConsole.MarkupLine($"\nTotal: [blue]{storageAccounts.Count}[/] storage accounts, [red]{storageAccounts.Count(s => s.StorageAccountResource.Data.AllowBlobPublicAccess == true)}[/] with public blob access enabled");

                    // Export if requested
                    if (!string.IsNullOrEmpty(settings.ExportFormat))
                    {
                        await ExportHelper.ExportDataAsync(
                            storageAccounts,
                            settings.ExportFormat,
                            "storage-accounts-all",
                            s => new[] { s.StorageAccountResource.Data.Name, s.SubscriptionName, s.StorageAccountResource.Data.Location.ToString(), s.StorageAccountResource.Data.Sku?.Name.ToString() ?? "N/A", s.StorageAccountResource.Data.Kind?.ToString() ?? "N/A", (s.StorageAccountResource.Data.AllowBlobPublicAccess == true) ? "Enabled" : "Disabled" },
                            new[] { "Name", "Subscription", "Location", "SKU", "Kind", "PublicBlobAccess" },
                            s => new { Name = s.StorageAccountResource.Data.Name, Subscription = s.SubscriptionName, Location = s.StorageAccountResource.Data.Location.ToString(), SKU = s.StorageAccountResource.Data.Sku?.Name.ToString(), Kind = s.StorageAccountResource.Data.Kind?.ToString(), PublicBlobAccess = s.StorageAccountResource.Data.AllowBlobPublicAccess == true }
                        );
                    }
                }
                else
                {
                    AnsiConsole.MarkupLine("[yellow]No storage accounts found.[/]");
                }
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]Failed to fetch storage accounts: {ex.Message}[/]");
                return -1;
            }

            return 0;
        }
    }
}
