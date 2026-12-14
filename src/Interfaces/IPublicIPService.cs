using AzureOpsCLI.Models;

namespace AzureOpsCLI.Interfaces
{
    public interface IPublicIPService
    {
        Task<List<PublicIPAddressExtended>> FetchAllPublicIPAddressesAsync();
        Task<List<PublicIPAddressExtended>> FetchPublicIPAddressesInSubscriptionAsync(string subscriptionId);
        Task<List<PublicIPAddressExtended>> FetchUnattachedPublicIPAddressesAsync();
        Task<List<PublicIPAddressExtended>> FetchUnattachedPublicIPAddressesInSubscriptionAsync(string subscriptionId);
    }
}
