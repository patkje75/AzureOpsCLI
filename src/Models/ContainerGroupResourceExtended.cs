using Azure.ResourceManager.ContainerInstance;


namespace AzureOpsCLI.Models
{
    public class ContainerGroupResourceExtended
    {
        public ContainerGroupResource ContainerGroup { get; set; } = null!;
        public string Status { get; set; } = string.Empty;
        public string SubscriptionName { get; set; } = string.Empty;
    }
}
