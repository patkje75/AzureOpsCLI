using Azure.ResourceManager.Compute;

namespace AzureOpsCLI.Models
{
    public class GalleryResourceExtended
    {
        public GalleryResource gallery { get; set; } = null!;
        public string SubscriptionName { get; set; } = string.Empty;

    }
}
