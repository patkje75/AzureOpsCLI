using Azure.Identity;
using Azure.ResourceManager;
using Azure.ResourceManager.Authorization;
using AzureOpsCLI.Interfaces;
using AzureOpsCLI.Models;
using Spectre.Console;

namespace AzureOpsCLI.Services
{
    public class RoleService : IRoleService
    {
        private readonly ArmClient _armClient;
        private readonly Dictionary<string, string> _roleNameCache = new();

        public RoleService()
        {
            _armClient = new ArmClient(new DefaultAzureCredential());
        }

        public async Task<List<RoleAssignmentItem>> FetchAllRoleAssignmentsAsync()
        {
            var items = new List<RoleAssignmentItem>();
            var seenIds = new HashSet<string>();
            var failedSubscriptions = new List<string>();

            await AnsiConsole.Status()
                .StartAsync("Fetching role assignments across subscriptions...", async ctx =>
                {
                    await foreach (var subscription in _armClient.GetSubscriptions())
                    {
                        ctx.Status($"Fetching role assignments for {subscription.Data.DisplayName}...");

                        try
                        {
                            await foreach (var assignment in subscription.GetRoleAssignments().GetAllAsync())
                            {
                                if (seenIds.Add(assignment.Data.Id!.ToString()))
                                {
                                    items.Add(await ToRoleAssignmentItemAsync(assignment.Data));
                                }
                            }
                        }
                        catch
                        {
                            failedSubscriptions.Add(subscription.Data.DisplayName);
                        }
                    }
                });

            if (failedSubscriptions.Any())
            {
                AnsiConsole.MarkupLine($"[yellow]Could not fetch role assignments for: {string.Join(", ", failedSubscriptions)}[/]");
            }

            return items;
        }

        public async Task<List<RoleAssignmentItem>> FetchRoleAssignmentsInSubscriptionAsync(string subscriptionId)
        {
            var items = new List<RoleAssignmentItem>();
            var subscription = _armClient.GetSubscriptionResource(new Azure.Core.ResourceIdentifier($"/subscriptions/{subscriptionId}"));

            await AnsiConsole.Status()
                .StartAsync("Fetching role assignments...", async ctx =>
                {
                    await foreach (var assignment in subscription.GetRoleAssignments().GetAllAsync())
                    {
                        items.Add(await ToRoleAssignmentItemAsync(assignment.Data));
                    }
                });

            return items;
        }

        private async Task<RoleAssignmentItem> ToRoleAssignmentItemAsync(Azure.ResourceManager.Authorization.RoleAssignmentData data)
        {
            return new RoleAssignmentItem
            {
                Id = data.Id?.ToString() ?? string.Empty,
                Scope = data.Scope,
                RoleName = await ResolveRoleNameAsync(data.RoleDefinitionId),
                PrincipalId = data.PrincipalId?.ToString() ?? "Unknown",
                PrincipalType = data.PrincipalType?.ToString() ?? "Unknown"
            };
        }

        private async Task<string> ResolveRoleNameAsync(Azure.Core.ResourceIdentifier roleDefinitionId)
        {
            var key = roleDefinitionId.ToString();

            if (_roleNameCache.TryGetValue(key, out var cachedName))
            {
                return cachedName;
            }

            string roleName;
            try
            {
                var roleDefResource = _armClient.GetAuthorizationRoleDefinitionResource(roleDefinitionId);
                var roleDef = await roleDefResource.GetAsync();
                roleName = roleDef.Value.Data.RoleName;
            }
            catch
            {
                roleName = roleDefinitionId.Name;
            }

            _roleNameCache[key] = roleName;
            return roleName;
        }
    }
}
