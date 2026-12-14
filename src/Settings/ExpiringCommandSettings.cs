using System.ComponentModel;
using Spectre.Console.Cli;

namespace AzureOpsCLI.Settings
{
    public class ExpiringCommandSettings : ListCommandSettings
    {
        [CommandOption("-d|--days <DAYS>")]
        [Description("Only show items expiring within this many days (default 30)")]
        public int Days { get; set; } = 30;
    }
}
