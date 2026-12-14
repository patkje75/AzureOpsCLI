using AzureOpsCLI.Interfaces;
using AzureOpsCLI.Settings;
using AzureOpsCLI.Helpers;
using Spectre.Console;
using Spectre.Console.Cli;

namespace AzureOpsCLI.Commands.role
{
    public class RoleListPrivilegedSubscriptionCommand : AsyncCommand<ListCommandSettings>
    {
        private readonly IRoleService _roleService;
        private readonly ISubscritionService _subscriptionService;

        public RoleListPrivilegedSubscriptionCommand(IRoleService roleService, ISubscritionService subscriptionService)
        {
            _roleService = roleService;
            _subscriptionService = subscriptionService;
        }

        public override async Task<int> ExecuteAsync(CommandContext context, ListCommandSettings settings)
        {
            try
            {
                var subscriptionChoices = await _subscriptionService.FetchSubscriptionsAsync();
                var selectedSubscription = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("Select a [green]subscription[/]:")
                        .PageSize(10)
                        .MoreChoicesText("[grey](Move up and down to reveal more subscriptions)[/]")
                        .AddChoices(subscriptionChoices));

                string subscriptionId = selectedSubscription.Split('(').Last().TrimEnd(')');

                var items = (await _roleService.FetchRoleAssignmentsInSubscriptionAsync(subscriptionId))
                    .Where(i => i.IsPrivileged)
                    .ToList();

                if (!string.IsNullOrEmpty(settings.Filter))
                {
                    items = items.Where(i =>
                        i.Scope.Contains(settings.Filter, StringComparison.OrdinalIgnoreCase) ||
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
                        table.AddRow($"[blue]{item.Scope}[/]", $"[red]{item.RoleName}[/]", item.PrincipalType, item.PrincipalId);
                    }

                    AnsiConsole.Write(table);
                    AnsiConsole.MarkupLine($"\nFound [red]{items.Count}[/] privileged role assignments (Owner, Contributor, User Access Administrator). Review these for least-privilege violations.");

                    if (!string.IsNullOrEmpty(settings.ExportFormat))
                    {
                        await ExportHelper.ExportDataAsync(
                            items,
                            settings.ExportFormat,
                            "role-assignments-privileged-subscription",
                            i => new[] { i.Scope, i.RoleName, i.PrincipalType, i.PrincipalId },
                            new[] { "Scope", "Role", "PrincipalType", "PrincipalId" },
                            i => new { i.Scope, i.RoleName, i.PrincipalType, i.PrincipalId }
                        );
                    }
                }
                else
                {
                    AnsiConsole.MarkupLine("[green]No privileged role assignments found for the selected subscription.[/]");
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
