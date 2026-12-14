using AzureOpsCLI.Models;

namespace AzureOpsCLI.Interfaces
{
    public interface INSGService
    {
        Task<List<NetworkSecurityGroupExtended>> FetchAllNSGsAsync();
        Task<List<NetworkSecurityGroupExtended>> FetchNSGsInSubscriptionAsync(string subscriptionId);
    }
}
