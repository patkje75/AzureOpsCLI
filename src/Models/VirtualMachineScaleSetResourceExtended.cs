using Azure.ResourceManager.Compute;

namespace AzureOpsCLI.Models
{
    public class VirtualMachineScaleSetResourceExtended
    {
        public VirtualMachineScaleSetResource VMSS { get; set; } = null!;
        public string SubscriptionName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public bool LatestModel { get; set; }
        public int numberOfInstances { get; set; }
    }
}
