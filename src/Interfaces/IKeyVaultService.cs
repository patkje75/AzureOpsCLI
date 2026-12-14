using AzureOpsCLI.Models;

namespace AzureOpsCLI.Interfaces
{
    public interface IKeyVaultService
    {
        Task<List<KeyVaultExtended>> FetchAllKeyVaultsAsync();
        Task<List<KeyVaultExtended>> FetchKeyVaultsInSubscriptionAsync(string subscriptionId);
        Task<List<KeyVaultExpiringItem>> FetchExpiringItemsAsync(int daysThreshold);
        Task<List<KeyVaultExpiringItem>> FetchExpiringItemsInSubscriptionAsync(string subscriptionId, int daysThreshold);
    }
}
