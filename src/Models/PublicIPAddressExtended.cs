using Azure.ResourceManager.Network;

namespace AzureOpsCLI.Models
{
    public class PublicIPAddressExtended
    {
        public PublicIPAddressResource PublicIPAddress { get; set; } = null!;
        public string SubscriptionName { get; set; } = string.Empty;
        public string SubscriptionId { get; set; } = string.Empty;
        public bool IsAttached => PublicIPAddress.Data.IPConfiguration != null;
        public string AttachedTo => GetAttachedResourceName();

        private string GetAttachedResourceName()
        {
            var configId = PublicIPAddress.Data.IPConfiguration?.Id;
            if (configId is null)
                return "Unattached";

            var parts = configId.ToString().Split('/');
            return parts.Length > 0 ? parts[^1] : "Unknown";
        }
    }
}
