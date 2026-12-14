using AzureOpsCLI.Interfaces;
using AzureOpsCLI.Settings;
using AzureOpsCLI.Helpers;
using Spectre.Console;
using Spectre.Console.Cli;

namespace AzureOpsCLI.Commands.keyvault
{
    public class KeyVaultListSubscriptionCommand : AsyncCommand<ListCommandSettings>
    {
        private readonly IKeyVaultService _keyVaultService;
        private readonly ISubscritionService _subscriptionService;

        public KeyVaultListSubscriptionCommand(IKeyVaultService keyVaultService, ISubscritionService subscriptionService)
        {
            _keyVaultService = keyVaultService;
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

                var vaults = await AnsiConsole.Status()
                    .StartAsync("Fetching key vaults...", async ctx =>
                    {
                        return await _keyVaultService.FetchKeyVaultsInSubscriptionAsync(subscriptionId);
                    });

                // Apply filter if specified
                if (!string.IsNullOrEmpty(settings.Filter))
                {
                    vaults = vaults.Where(v => v.KeyVault.Data.Name.Contains(settings.Filter, StringComparison.OrdinalIgnoreCase)).ToList();
                }

                if (vaults != null && vaults.Any())
                {
                    var table = new Table();
                    table.AddColumn(new TableColumn("[bold]Name[/]").Width(30));
                    table.AddColumn(new TableColumn("[bold]Location[/]").Width(15));
                    table.AddColumn(new TableColumn("[bold]SKU[/]").Width(10));
                    table.AddColumn(new TableColumn("[bold]RBAC Auth[/]").Width(10));
                    table.AddColumn(new TableColumn("[bold]Purge Protection[/]").Width(16));

                    foreach (var vault in vaults)
                    {
                        var data = vault.KeyVault.Data;
                        var rbac = data.Properties.EnableRbacAuthorization == true;
                        var purgeProtection = data.Properties.EnablePurgeProtection == true;

                        table.AddRow(
                            $"[blue]{data.Name}[/]",
                            data.Location.ToString(),
                            data.Properties.Sku?.Name.ToString() ?? "N/A",
                            rbac ? "[green]Yes[/]" : "[yellow]No[/]",
                            purgeProtection ? "[green]Yes[/]" : "[yellow]No[/]"
                        );
                    }

                    AnsiConsole.Write(table);
                    AnsiConsole.MarkupLine($"\nTotal: [blue]{vaults.Count}[/] key vaults");

                    // Export if requested
                    if (!string.IsNullOrEmpty(settings.ExportFormat))
                    {
                        await ExportHelper.ExportDataAsync(
                            vaults,
                            settings.ExportFormat,
                            "key-vaults-subscription",
                            v => new[] { v.KeyVault.Data.Name, v.KeyVault.Data.Location.ToString(), v.KeyVault.Data.Properties.Sku?.Name.ToString() ?? "N/A", (v.KeyVault.Data.Properties.EnableRbacAuthorization == true).ToString(), (v.KeyVault.Data.Properties.EnablePurgeProtection == true).ToString() },
                            new[] { "Name", "Location", "SKU", "RbacAuthorization", "PurgeProtection" },
                            v => new { Name = v.KeyVault.Data.Name, Location = v.KeyVault.Data.Location.ToString(), SKU = v.KeyVault.Data.Properties.Sku?.Name.ToString(), RbacAuthorization = v.KeyVault.Data.Properties.EnableRbacAuthorization == true, PurgeProtection = v.KeyVault.Data.Properties.EnablePurgeProtection == true }
                        );
                    }
                }
                else
                {
                    AnsiConsole.MarkupLine("[yellow]No key vaults found in the selected subscription.[/]");
                }
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]Failed to fetch key vaults: {ex.Message}[/]");
                return -1;
            }

            return 0;
        }
    }
}
