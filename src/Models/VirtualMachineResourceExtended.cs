using Azure.ResourceManager.Compute;

namespace AzureOpsCLI.Models
{
    public class VirtualMachineResourceExtended
    {
        public VirtualMachineResource VM { get; set; } = null!;
        public string SubscriptionName { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;
    }
}
