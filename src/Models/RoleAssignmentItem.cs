namespace AzureOpsCLI.Models
{
    public class RoleAssignmentItem
    {
        public string Id { get; set; } = string.Empty;
        public string Scope { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public string PrincipalId { get; set; } = string.Empty;
        public string PrincipalType { get; set; } = string.Empty;

        public static readonly string[] PrivilegedRoles = { "Owner", "Contributor", "User Access Administrator" };

        public bool IsPrivileged => PrivilegedRoles.Contains(RoleName, StringComparer.OrdinalIgnoreCase);
    }
}
