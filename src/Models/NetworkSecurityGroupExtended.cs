using Azure.ResourceManager.Network;
using Azure.ResourceManager.Network.Models;

namespace AzureOpsCLI.Models
{
    public class RiskyRule
    {
        public string RuleName { get; set; } = string.Empty;
        public int? Priority { get; set; }
        public string Protocol { get; set; } = string.Empty;
        public string Source { get; set; } = string.Empty;
        public string DestinationPorts { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
    }

    public class NetworkSecurityGroupExtended
    {
        private static readonly HashSet<string> InternetSources = new(StringComparer.OrdinalIgnoreCase)
        {
            "*", "0.0.0.0/0", "internet", "any"
        };

        private static readonly int[] SensitivePorts = { 22, 23, 21, 3389, 1433, 3306, 5432, 445, 5985, 5986 };

        public NetworkSecurityGroupResource NetworkSecurityGroup { get; set; } = null!;
        public string SubscriptionName { get; set; } = string.Empty;
        public string SubscriptionId { get; set; } = string.Empty;

        public List<RiskyRule> RiskyRules => FindRiskyRules();
        public bool HasRiskyRules => RiskyRules.Count > 0;

        private List<RiskyRule> FindRiskyRules()
        {
            var risky = new List<RiskyRule>();

            foreach (var rule in NetworkSecurityGroup.Data.SecurityRules)
            {
                if (rule.Direction != SecurityRuleDirection.Inbound || rule.Access != SecurityRuleAccess.Allow)
                    continue;

                var sources = GetValues(rule.SourceAddressPrefix, rule.SourceAddressPrefixes);
                if (!sources.Any(s => InternetSources.Contains(s)))
                    continue;

                var ports = GetValues(rule.DestinationPortRange, rule.DestinationPortRanges);
                var isAnyPort = ports.Any(p => p == "*");
                var sensitivePort = ports.FirstOrDefault(p => SensitivePorts.Any(sp => PortSpecIncludes(p, sp)));

                if (isAnyPort || sensitivePort != null)
                {
                    risky.Add(new RiskyRule
                    {
                        RuleName = rule.Name,
                        Priority = rule.Priority,
                        Protocol = rule.Protocol?.ToString() ?? "*",
                        Source = string.Join(",", sources),
                        DestinationPorts = string.Join(",", ports),
                        Reason = isAnyPort
                            ? "All ports open to internet"
                            : $"Sensitive port {sensitivePort} open to internet"
                    });
                }
            }

            return risky;
        }

        private static List<string> GetValues(string? single, IList<string>? multiple)
        {
            var values = new List<string>();
            if (!string.IsNullOrEmpty(single))
                values.Add(single);
            if (multiple != null)
                values.AddRange(multiple);
            return values;
        }

        private static bool PortSpecIncludes(string portSpec, int port)
        {
            if (portSpec == "*")
                return true;

            if (portSpec.Contains('-'))
            {
                var parts = portSpec.Split('-');
                if (parts.Length == 2 && int.TryParse(parts[0], out var lo) && int.TryParse(parts[1], out var hi))
                    return port >= lo && port <= hi;
                return false;
            }

            return int.TryParse(portSpec, out var exact) && exact == port;
        }
    }
}
