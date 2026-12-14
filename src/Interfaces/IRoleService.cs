using AzureOpsCLI.Models;

namespace AzureOpsCLI.Interfaces
{
    public interface IRoleService
    {
        Task<List<RoleAssignmentItem>> FetchAllRoleAssignmentsAsync();
        Task<List<RoleAssignmentItem>> FetchRoleAssignmentsInSubscriptionAsync(string subscriptionId);
    }
}
