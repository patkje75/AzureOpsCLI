using Azure.ResourceManager.Compute;

namespace AzureOpsCLI.Models
{
    public class VirtualMachineScaleSetVmResourceExtended
    {
        public VirtualMachineScaleSetVmResource VMSSVm { get; set; } = null!;
        public VirtualMachineScaleSetResource VMSS { get; set; } = null!;
        public string SubscriptionName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;

    }
}
