using Azure.ResourceManager.ApiManagement;

namespace AzureOpsCLI.Models
{
    public class ApiManagementServiceResourceExtended
    {
        public ApiManagementServiceResource APIManagementService { get; set; } = null!;
        public string SubscriptionName { get; set; } = string.Empty;
    }
}
