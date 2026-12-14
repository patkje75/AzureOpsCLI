using AzureOpsCLI.Interfaces;
using AzureOpsCLI.Settings;
using AzureOpsCLI.Helpers;
using Spectre.Console;
using Spectre.Console.Cli;

namespace AzureOpsCLI.Commands.role
{
    public class RoleListAllCommand : AsyncCommand<ListCommandSettings>
    {
        private readonly IRoleService _roleService;

        public RoleListAllCommand(IRoleService roleService)
        {
            _roleService = roleService;
        }

        public override async Task<int> ExecuteAsync(CommandContext context, ListCommandSettings settings)
        {
            try
            {
                var items = await _roleService.FetchAllRoleAssignmentsAsync();

                if (!string.IsNullOrEmpty(settings.Filter))
                {
                    items = items.Where(i =>
                        i.Scope.Contains(settings.Filter, StringComparison.OrdinalIgnoreCase) ||
                        i.RoleName.Contains(settings.Filter, StringComparison.OrdinalIgnoreCase) ||
                        i.PrincipalId.Contains(settings.Filter, StringComparison.OrdinalIgnoreCase)
                    ).ToList();
                }

                if (items.Any())
                {
                    var table = new Table();
                    table.AddColumn(new TableColumn("[bold]Scope[/]").Width(60));
                    table.AddColumn(new TableColumn("[bold]Role[/]").Width(25));
                    table.AddColumn(new TableColumn("[bold]Principal Type[/]").Width(16));
                    table.AddColumn(new TableColumn("[bold]Principal Id[/]").Width(38));

                    foreach (var item in items.OrderBy(i => i.Scope))
                    {
                        var roleMarkup = item.IsPrivileged ? $"[red]{item.RoleName}[/]" : item.RoleName;
                        table.AddRow($"[blue]{item.Scope}[/]", roleMarkup, item.PrincipalType, item.PrincipalId);
                    }

                    AnsiConsole.Write(table);
                    AnsiConsole.MarkupLine($"\nTotal: [blue]{items.Count}[/] role assignments. [red]{items.Count(i => i.IsPrivileged)}[/] grant a privileged role (Owner, Contributor, User Access Administrator).");

                    if (!string.IsNullOrEmpty(settings.ExportFormat))
                    {
                        await ExportHelper.ExportDataAsync(
                            items,
                            settings.ExportFormat,
                            "role-assignments-all",
                            i => new[] { i.Scope, i.RoleName, i.PrincipalType, i.PrincipalId },
                            new[] { "Scope", "Role", "PrincipalType", "PrincipalId" },
                            i => new { i.Scope, i.RoleName, i.PrincipalType, i.PrincipalId }
                        );
                    }
                }
                else
                {
                    AnsiConsole.MarkupLine("[yellow]No role assignments found.[/]");
                }
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]Failed to fetch role assignments: {ex.Message}[/]");
                return -1;
            }

            return 0;
        }
    }
}
