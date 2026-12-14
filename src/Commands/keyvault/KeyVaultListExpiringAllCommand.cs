using AzureOpsCLI.Interfaces;
using AzureOpsCLI.Settings;
using AzureOpsCLI.Helpers;
using Spectre.Console;
using Spectre.Console.Cli;

namespace AzureOpsCLI.Commands.keyvault
{
    public class KeyVaultListExpiringAllCommand : AsyncCommand<ExpiringCommandSettings>
    {
        private readonly IKeyVaultService _keyVaultService;

        public KeyVaultListExpiringAllCommand(IKeyVaultService keyVaultService)
        {
            _keyVaultService = keyVaultService;
        }

        public override async Task<int> ExecuteAsync(CommandContext context, ExpiringCommandSettings settings)
        {
            try
            {
                var items = await _keyVaultService.FetchExpiringItemsAsync(settings.Days);

                // Apply filter if specified
                if (!string.IsNullOrEmpty(settings.Filter))
                {
                    items = items.Where(i => i.ItemName.Contains(settings.Filter, StringComparison.OrdinalIgnoreCase)
                        || i.VaultName.Contains(settings.Filter, StringComparison.OrdinalIgnoreCase)).ToList();
                }

                if (items != null && items.Any())
                {
                    var table = new Table();
                    table.AddColumn(new TableColumn("[bold]Vault[/]").Width(25));
                    table.AddColumn(new TableColumn("[bold]Subscription[/]").Width(20));
                    table.AddColumn(new TableColumn("[bold]Type[/]").Width(12));
                    table.AddColumn(new TableColumn("[bold]Name[/]").Width(25));
                    table.AddColumn(new TableColumn("[bold]Expires On[/]").Width(20));
                    table.AddColumn(new TableColumn("[bold]Status[/]").Width(16));

                    foreach (var item in items)
                    {
                        var statusColor = item.IsExpired ? "red" : "yellow";
                        var statusText = item.IsExpired ? $"Expired {-item.DaysRemaining}d ago" : $"{item.DaysRemaining}d remaining";

                        table.AddRow(
                            $"[blue]{item.VaultName}[/]",
                            item.SubscriptionName,
                            item.ItemType,
                            item.ItemName,
                            item.ExpiresOn.ToString("yyyy-MM-dd HH:mm"),
                            $"[{statusColor}]{statusText}[/]"
                        );
                    }

                    AnsiConsole.Write(table);
                    AnsiConsole.MarkupLine($"\nTotal: [yellow]{items.Count}[/] secrets/certificates expiring within [blue]{settings.Days}[/] days, [red]{items.Count(i => i.IsExpired)}[/] already expired");

                    // Export if requested
                    if (!string.IsNullOrEmpty(settings.ExportFormat))
                    {
                        await ExportHelper.ExportDataAsync(
                            items,
                            settings.ExportFormat,
                            "key-vault-expiring-all",
                            i => new[] { i.VaultName, i.SubscriptionName, i.ItemType, i.ItemName, i.ExpiresOn.ToString("yyyy-MM-dd HH:mm"), i.DaysRemaining.ToString() },
                            new[] { "Vault", "Subscription", "Type", "Name", "ExpiresOn", "DaysRemaining" },
                            i => new { Vault = i.VaultName, Subscription = i.SubscriptionName, Type = i.ItemType, Name = i.ItemName, ExpiresOn = i.ExpiresOn, DaysRemaining = i.DaysRemaining }
                        );
                    }
                }
                else
                {
                    AnsiConsole.MarkupLine($"[green]No secrets or certificates expiring within {settings.Days} days.[/]");
                }
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]Failed to scan key vaults: {ex.Message}[/]");
                return -1;
            }

            return 0;
        }
    }
}
