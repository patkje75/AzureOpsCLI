using Azure.Identity;
using Azure.ResourceManager;
using Azure.ResourceManager.Network;
using AzureOpsCLI.Interfaces;
using AzureOpsCLI.Models;

namespace AzureOpsCLI.Services
{
    public class PublicIPService : IPublicIPService
    {
        private readonly ArmClient _armClient;

        public PublicIPService()
        {
            _armClient = new ArmClient(new DefaultAzureCredential());
        }

        public async Task<List<PublicIPAddressExtended>> FetchAllPublicIPAddressesAsync()
        {
            var publicIps = new List<PublicIPAddressExtended>();

            await foreach (var subscription in _armClient.GetSubscriptions())
            {
                var publicIpCollection = subscription.GetPublicIPAddressesAsync();
                await foreach (var publicIp in publicIpCollection)
                {
                    publicIps.Add(new PublicIPAddressExtended
                    {
                        PublicIPAddress = publicIp,
                        SubscriptionName = subscription.Data.DisplayName,
                        SubscriptionId = subscription.Data.SubscriptionId
                    });
                }
            }

            return publicIps;
        }

        public async Task<List<PublicIPAddressExtended>> FetchPublicIPAddressesInSubscriptionAsync(string subscriptionId)
        {
            var publicIps = new List<PublicIPAddressExtended>();
            var subscription = _armClient.GetSubscriptionResource(new Azure.Core.ResourceIdentifier($"/subscriptions/{subscriptionId}"));

            var publicIpCollection = subscription.GetPublicIPAddressesAsync();
            await foreach (var publicIp in publicIpCollection)
            {
                publicIps.Add(new PublicIPAddressExtended
                {
                    PublicIPAddress = publicIp,
                    SubscriptionName = subscription.Data.DisplayName,
                    SubscriptionId = subscription.Data.SubscriptionId
                });
            }

            return publicIps;
        }

        public async Task<List<PublicIPAddressExtended>> FetchUnattachedPublicIPAddressesAsync()
        {
            var publicIps = await FetchAllPublicIPAddressesAsync();
            return publicIps.Where(p => !p.IsAttached).ToList();
        }

        public async Task<List<PublicIPAddressExtended>> FetchUnattachedPublicIPAddressesInSubscriptionAsync(string subscriptionId)
        {
            var publicIps = await FetchPublicIPAddressesInSubscriptionAsync(subscriptionId);
            return publicIps.Where(p => !p.IsAttached).ToList();
        }
    }
}
