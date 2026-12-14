using Azure.Core;
using Azure.Identity;
using Azure.ResourceManager;
using Azure.ResourceManager.KeyVault;
using Azure.Security.KeyVault.Secrets;
using Azure.Security.KeyVault.Certificates;
using AzureOpsCLI.Interfaces;
using AzureOpsCLI.Models;
using Spectre.Console;

namespace AzureOpsCLI.Services
{
    public class KeyVaultService : IKeyVaultService
    {
        private readonly ArmClient _armClient;
        private readonly TokenCredential _credential;

        public KeyVaultService()
        {
            _credential = new DefaultAzureCredential();
            _armClient = new ArmClient(_credential);
        }

        public async Task<List<KeyVaultExtended>> FetchAllKeyVaultsAsync()
        {
            var vaults = new List<KeyVaultExtended>();

            await foreach (var subscription in _armClient.GetSubscriptions())
            {
                var vaultCollection = subscription.GetKeyVaultsAsync();
                await foreach (var vault in vaultCollection)
                {
                    vaults.Add(new KeyVaultExtended
                    {
                        KeyVault = vault,
                        SubscriptionName = subscription.Data.DisplayName,
                        SubscriptionId = subscription.Data.SubscriptionId
                    });
                }
            }

            return vaults;
        }

        public async Task<List<KeyVaultExtended>> FetchKeyVaultsInSubscriptionAsync(string subscriptionId)
        {
            var vaults = new List<KeyVaultExtended>();
            var subscription = _armClient.GetSubscriptionResource(new ResourceIdentifier($"/subscriptions/{subscriptionId}"));

            var vaultCollection = subscription.GetKeyVaultsAsync();
            await foreach (var vault in vaultCollection)
            {
                vaults.Add(new KeyVaultExtended
                {
                    KeyVault = vault,
                    SubscriptionName = subscription.Data.DisplayName,
                    SubscriptionId = subscription.Data.SubscriptionId
                });
            }

            return vaults;
        }

        public async Task<List<KeyVaultExpiringItem>> FetchExpiringItemsAsync(int daysThreshold)
        {
            var vaults = await FetchAllKeyVaultsAsync();
            return await FetchExpiringItemsForVaultsAsync(vaults, daysThreshold);
        }

        public async Task<List<KeyVaultExpiringItem>> FetchExpiringItemsInSubscriptionAsync(string subscriptionId, int daysThreshold)
        {
            var vaults = await FetchKeyVaultsInSubscriptionAsync(subscriptionId);
            return await FetchExpiringItemsForVaultsAsync(vaults, daysThreshold);
        }

        private async Task<List<KeyVaultExpiringItem>> FetchExpiringItemsForVaultsAsync(List<KeyVaultExtended> vaults, int daysThreshold)
        {
            var items = new List<KeyVaultExpiringItem>();
            var skippedVaults = new List<string>();
            var cutoff = DateTimeOffset.UtcNow.AddDays(daysThreshold);

            await AnsiConsole.Status()
                .StartAsync("Scanning key vaults for expiring secrets and certificates...", async ctx =>
                {
                    foreach (var vault in vaults)
                    {
                        var vaultName = vault.KeyVault.Data.Name;
                        var vaultUri = vault.KeyVault.Data.Properties.VaultUri;
                        ctx.Status($"Scanning key vault {vaultName}...");

                        var accessible = false;

                        try
                        {
                            var secretClient = new SecretClient(vaultUri, _credential);
                            await foreach (var secretProps in secretClient.GetPropertiesOfSecretsAsync())
                            {
                                accessible = true;
                                if (secretProps.ExpiresOn.HasValue && secretProps.ExpiresOn.Value <= cutoff)
                                {
                                    items.Add(new KeyVaultExpiringItem
                                    {
                                        VaultName = vaultName,
                                        SubscriptionName = vault.SubscriptionName,
                                        ItemType = "Secret",
                                        ItemName = secretProps.Name,
                                        ExpiresOn = secretProps.ExpiresOn.Value
                                    });
                                }
                            }
                        }
                        catch
                        {
                            // No access to secrets in this vault, continue with certificates
                        }

                        try
                        {
                            var certificateClient = new CertificateClient(vaultUri, _credential);
                            await foreach (var certProps in certificateClient.GetPropertiesOfCertificatesAsync())
                            {
                                accessible = true;
                                if (certProps.ExpiresOn.HasValue && certProps.ExpiresOn.Value <= cutoff)
                                {
                                    items.Add(new KeyVaultExpiringItem
                                    {
                                        VaultName = vaultName,
                                        SubscriptionName = vault.SubscriptionName,
                                        ItemType = "Certificate",
                                        ItemName = certProps.Name,
                                        ExpiresOn = certProps.ExpiresOn.Value
                                    });
                                }
                            }
                        }
                        catch
                        {
                            // No access to certificates in this vault
                        }

                        if (!accessible)
                        {
                            skippedVaults.Add(vaultName);
                        }
                    }
                });

            if (skippedVaults.Any())
            {
                AnsiConsole.MarkupLine($"[yellow]Skipped {skippedVaults.Count} key vault(s) due to missing access: {string.Join(", ", skippedVaults)}[/]");
            }

            return items.OrderBy(i => i.ExpiresOn).ToList();
        }
    }
}
