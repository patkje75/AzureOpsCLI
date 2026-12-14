using Azure.ResourceManager.Resources;

namespace AzureOpsCLI.Models
{
    public class ResourceGroupExtended
    {
        public ResourceGroupResource ResourceGroup { get; set; } = null!;
        public string SubscriptionName { get; set; } = string.Empty;
    }
}
