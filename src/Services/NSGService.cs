using Azure.Identity;
using Azure.ResourceManager;
using Azure.ResourceManager.Network;
using AzureOpsCLI.Interfaces;
using AzureOpsCLI.Models;

namespace AzureOpsCLI.Services
{
    public class NSGService : INSGService
    {
        private readonly ArmClient _armClient;

        public NSGService()
        {
            _armClient = new ArmClient(new DefaultAzureCredential());
        }

        public async Task<List<NetworkSecurityGroupExtended>> FetchAllNSGsAsync()
        {
            var nsgs = new List<NetworkSecurityGroupExtended>();

            await foreach (var subscription in _armClient.GetSubscriptions())
            {
                var nsgCollection = subscription.GetNetworkSecurityGroupsAsync();
                await foreach (var nsg in nsgCollection)
                {
                    nsgs.Add(new NetworkSecurityGroupExtended
                    {
                        NetworkSecurityGroup = nsg,
                        SubscriptionName = subscription.Data.DisplayName,
                        SubscriptionId = subscription.Data.SubscriptionId
                    });
                }
            }

            return nsgs;
        }

        public async Task<List<NetworkSecurityGroupExtended>> FetchNSGsInSubscriptionAsync(string subscriptionId)
        {
            var nsgs = new List<NetworkSecurityGroupExtended>();
            var subscription = _armClient.GetSubscriptionResource(new Azure.Core.ResourceIdentifier($"/subscriptions/{subscriptionId}"));

            var nsgCollection = subscription.GetNetworkSecurityGroupsAsync();
            await foreach (var nsg in nsgCollection)
            {
                nsgs.Add(new NetworkSecurityGroupExtended
                {
                    NetworkSecurityGroup = nsg,
                    SubscriptionName = subscription.Data.DisplayName,
                    SubscriptionId = subscription.Data.SubscriptionId
                });
            }

            return nsgs;
        }
    }
}
