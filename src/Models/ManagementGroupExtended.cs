using Azure.ResourceManager.ManagementGroups.Models;

namespace AzureOpsCLI.Models
{
    public class ManagementGroupExtended
    {
        public string DisplayName { get; set; } = string.Empty;
        public string Parent { get; set; } = string.Empty;
        public List<ManagementGroupChildInfo> Children { get; set; } = new();
    }
}
