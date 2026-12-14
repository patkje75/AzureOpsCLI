using AzureOpsCLI.Models;

namespace AzureOpsCLI.Interfaces
{
    public interface ICostService
    {
        Task<List<CostItem>> FetchCostByResourceGroupAsync(string subscriptionId, int days);
        Task<List<CostItem>> FetchCostBySubscriptionAsync(int days);
    }
}
