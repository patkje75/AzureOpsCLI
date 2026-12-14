using Azure.ResourceManager.KeyVault;

namespace AzureOpsCLI.Models
{
    public class KeyVaultExtended
    {
        public KeyVaultResource KeyVault { get; set; } = null!;
        public string SubscriptionName { get; set; } = string.Empty;
        public string SubscriptionId { get; set; } = string.Empty;
    }

    public class KeyVaultExpiringItem
    {
        public string VaultName { get; set; } = string.Empty;
        public string SubscriptionName { get; set; } = string.Empty;
        public string ItemType { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public DateTimeOffset ExpiresOn { get; set; }
        public int DaysRemaining => (int)Math.Floor((ExpiresOn - DateTimeOffset.UtcNow).TotalDays);
        public bool IsExpired => DaysRemaining < 0;
    }
}
