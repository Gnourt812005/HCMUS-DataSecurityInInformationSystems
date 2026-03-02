using oracle_access_control.Views.Components;
using System.Collections.ObjectModel;

namespace oracle_access_control.Models
{
    /// <summary>
    /// Wrapper class for grouping a privilege with its specific column selections.
    /// Each privilege has its own independent collection of columns with separate IsChecked states.
    /// </summary>
    public class ColumnPrivilegeGroup
    {
        public string PrivilegeName { get; set; } = string.Empty;

        public string Title => $"{PrivilegeName} Column Permissions";

        // Each privilege has its own independent collection of columns
        public ObservableCollection<ColumnItem> Columns { get; set; } = new();
    }
}
