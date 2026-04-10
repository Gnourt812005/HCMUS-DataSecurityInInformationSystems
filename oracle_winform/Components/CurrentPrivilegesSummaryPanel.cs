using System.Collections.ObjectModel;

namespace oracle_winform.Components
{
    public partial class CurrentPrivilegesSummaryPanel : UserControl
    {
        private List<string> _currentObjectPrivileges = new();
        private List<string> _currentSystemPrivileges = new();

        // Event for revoke request
        public event EventHandler<RevokePrivilegeEventArgs>? RevokeRequested;

        public CurrentPrivilegesSummaryPanel()
        {
            InitializeComponent();
            InitializeDataGridView();
        }

        private void InitializeDataGridView()
        {
            dgvPrivileges.AutoGenerateColumns = false;
            dgvPrivileges.Columns.Clear();

            // Allow multi-select on rows
            dgvPrivileges.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPrivileges.MultiSelect = true;

            // Object privilege columns
            dgvPrivileges.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colOwner",
                HeaderText = "Owner",
                DataPropertyName = "Owner",
                Width = 120,
                ReadOnly = true
            });

            dgvPrivileges.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colObject",
                HeaderText = "Object",
                DataPropertyName = "Object",
                Width = 150,
                ReadOnly = true
            });

            dgvPrivileges.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colPrivilege",
                HeaderText = "Privilege",
                DataPropertyName = "Privilege",
                Width = 100,
                ReadOnly = true
            });

            dgvPrivileges.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colColumns",
                HeaderText = "Columns",
                DataPropertyName = "Columns",
                Width = 200,
                ReadOnly = true
            });

            dgvPrivileges.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "colGrantOption",
                HeaderText = "With Grant",
                DataPropertyName = "WithGrant",
                Width = 80,
                ReadOnly = true
            });
        }

        public void SetObjectPrivileges(List<string> privileges)
        {
            _currentObjectPrivileges = privileges ?? new List<string>();
            RefreshDataGridView();
        }

        public void SetSystemPrivileges(List<string> privileges)
        {
            _currentSystemPrivileges = privileges ?? new List<string>();
            RefreshDataGridView();
        }

        public void Clear()
        {
            _currentObjectPrivileges.Clear();
            _currentSystemPrivileges.Clear();
            if (dgvPrivileges != null && !dgvPrivileges.IsDisposed)
            {
                dgvPrivileges.DataSource = null;
                dgvPrivileges.Rows.Clear();
            }
        }

        private void RefreshDataGridView()
        {
            try
            {
                if (dgvPrivileges == null || dgvPrivileges.IsDisposed)
                    return;

                dgvPrivileges.DataSource = null;
                dgvPrivileges.Rows.Clear();

                bool isSystemMode = btnTogglePrivilegeType?.Tag?.ToString() == "System";

                if (isSystemMode)
                {
                    PopulateSystemPrivilegesTable();
                }
                else
                {
                    PopulateObjectPrivilegesTable();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[CurrentPrivilegesSummaryPanel] Error refreshing: {ex.Message}");
            }
        }

        private void PopulateObjectPrivilegesTable()
        {
            try
            {
                dgvPrivileges.Columns["colOwner"].Visible = true;
                dgvPrivileges.Columns["colObject"].HeaderText = "Object";
                dgvPrivileges.Columns["colObject"].Visible = true;
                dgvPrivileges.Columns["colPrivilege"].Visible = true;
                dgvPrivileges.Columns["colColumns"].Visible = true;
                dgvPrivileges.Columns["colGrantOption"].Visible = true;

                if (_currentObjectPrivileges == null || _currentObjectPrivileges.Count == 0)
                {
                    dgvPrivileges.Rows.Add("", "(No privileges granted)", "", "", false);
                    return;
                }

                foreach (var privString in _currentObjectPrivileges)
                {
                    try
                    {
                        System.Diagnostics.Debug.WriteLine($"[CurrentPrivilegesSummaryPanel] Parsing: {privString}");
                        
                        // Parse format: "OWNER.TABLE: PRIVILEGE (COLUMN) [WITH GRANT]"
                        var (owner, obj, privilege, column, withGrant) = ParseObjectPrivilegeString(privString);
                        
                        System.Diagnostics.Debug.WriteLine($"[CurrentPrivilegesSummaryPanel] Parsed - Owner: {owner}, Obj: {obj}, Priv: {privilege}, Col: {column}, Grant: {withGrant}");
                        
                        dgvPrivileges.Rows.Add(owner, obj, privilege, column, withGrant);
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"[CurrentPrivilegesSummaryPanel] Error parsing row: {privString} - {ex.Message}");
                        dgvPrivileges.Rows.Add("ERROR", "Parse Error", privString, "", false);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[CurrentPrivilegesSummaryPanel] Error populating object privileges: {ex.Message}");
                dgvPrivileges.Rows.Add("", "ERROR: Failed to display", "", "", false);
            }
        }

        private void PopulateSystemPrivilegesTable()
        {
            dgvPrivileges.Columns["colOwner"].Visible = false;
            dgvPrivileges.Columns["colObject"].HeaderText = "System Privilege";
            dgvPrivileges.Columns["colObject"].Visible = true;
            dgvPrivileges.Columns["colPrivilege"].Visible = false;
            dgvPrivileges.Columns["colColumns"].Visible = false;
            dgvPrivileges.Columns["colGrantOption"].Visible = true;

            if (_currentSystemPrivileges == null || _currentSystemPrivileges.Count == 0)
            {
                dgvPrivileges.Rows.Add("", "(No privileges granted)", "", "", false);
                return;
            }

            try
            {
                foreach (var privString in _currentSystemPrivileges)
                {
                    // Parse format: "PRIVILEGE (WITH ADMIN OPTION)"
                    var (privilege, withAdmin) = ParseSystemPrivilegeString(privString);
                    dgvPrivileges.Rows.Add("", privilege, "", "", withAdmin);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[CurrentPrivilegesSummaryPanel] Error populating system privileges: {ex.Message}");
                dgvPrivileges.Rows.Add("", "ERROR: Failed to display", "", "", false);
            }
        }

        private (string owner, string obj, string privilege, string column, bool withGrant) ParseObjectPrivilegeString(string privString)
        {
            string owner = "";
            string obj = "";
            string privilege = "";
            string column = "";
            bool withGrant = false;

            try
            {
                if (string.IsNullOrWhiteSpace(privString))
                    return (owner, obj, privilege, column, withGrant);

                string workingString = privString.Trim();

                if (workingString.Contains("(WITH GRANT OPTION)", StringComparison.OrdinalIgnoreCase))
                {
                    withGrant = true;
                    workingString = workingString.Replace(" (WITH GRANT OPTION)", "", StringComparison.OrdinalIgnoreCase).Trim();
                }

                if (workingString.Contains("[WITH GRANT]", StringComparison.OrdinalIgnoreCase))
                {
                    withGrant = true;
                    workingString = workingString.Replace(" [WITH GRANT]", "", StringComparison.OrdinalIgnoreCase).Trim();
                }

                // Format 2: PRIVILEGE ON OWNER.TABLE
                var onIndex = workingString.IndexOf(" ON ", StringComparison.OrdinalIgnoreCase);
                if (onIndex > 0)
                {
                    privilege = workingString[..onIndex].Trim();
                    var objectPart = workingString[(onIndex + 4)..].Trim();

                    var dotParts = objectPart.Split('.');
                    if (dotParts.Length >= 2)
                    {
                        owner = dotParts[0].Trim();
                        obj = dotParts[1].Trim();
                    }
                    else
                    {
                        obj = objectPart;
                    }

                    return (owner, obj, privilege, column, withGrant);
                }

                // Format 1: OWNER.TABLE: PRIVILEGE ...
                var colonParts = workingString.Split(':');
                if (colonParts.Length >= 2)
                {
                    var objectPart = colonParts[0].Trim();
                    var privPart = colonParts[1].Trim();

                    var dotParts = objectPart.Split('.');
                    if (dotParts.Length >= 2)
                    {
                        owner = dotParts[0].Trim();
                        obj = dotParts[1].Trim();
                    }
                    else if (dotParts.Length == 1)
                    {
                        obj = dotParts[0].Trim();
                    }

                    if (privPart.Contains('('))
                    {
                        var parenIndex = privPart.IndexOf('(');
                        privilege = privPart[..parenIndex].Trim();
                        var columnPart = privPart[(parenIndex + 1)..];
                        column = columnPart.EndsWith(")") ? columnPart[..^1].Trim() : columnPart.Trim();
                    }
                    else
                    {
                        privilege = privPart;
                    }

                    return (owner, obj, privilege, column, withGrant);
                }

                // Short fallback
                privilege = workingString;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ParseObjectPrivilegeString] Exception: {ex.Message}");
                privilege = privString;
            }

            return (owner, obj, privilege, column, withGrant);
        }

        private (string privilege, bool withAdmin) ParseSystemPrivilegeString(string privString)
        {
            // Expected format: "PRIVILEGE (WITH ADMIN OPTION)"
            bool withAdmin = false;
            string privilege = privString;

            if (privString.Contains("(WITH ADMIN OPTION)"))
            {
                withAdmin = true;
                privilege = privString.Replace(" (WITH ADMIN OPTION)", "").Trim();
            }

            return (privilege, withAdmin);
        }

        private void BtnTogglePrivilegeType_Click(object? sender, EventArgs e)
        {
            try
            {
                bool isSystemMode = btnTogglePrivilegeType?.Tag?.ToString() == "System";
                
                if (isSystemMode)
                {
                    // Switch to Object Privileges
                    btnTogglePrivilegeType.Tag = "Object";
                    btnTogglePrivilegeType.Text = "🔐 Show System Privileges";
                    lblTitle.Text = "📦 Current Object Privileges";
                }
                else
                {
                    // Switch to System Privileges
                    btnTogglePrivilegeType.Tag = "System";
                    btnTogglePrivilegeType.Text = "📋 Show Object Privileges";
                    lblTitle.Text = "🔐 Current System Privileges";
                }

                // Always refresh after toggling
                RefreshDataGridView();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[CurrentPrivilegesSummaryPanel] Error toggling view: {ex.Message}");
            }
        }

        private void BtnRevoke_Click(object? sender, EventArgs e)
        {
            RevokeSelectedPrivileges();
        }

        // ============================================================================
        // REVOKE FUNCTIONALITY
        // ============================================================================

        /// <summary>
        /// Gets the selected privilege strings from the DataGridView
        /// </summary>
        public List<string> GetSelectedPrivileges()
        {
            var selectedPrivileges = new List<string>();

            foreach (DataGridViewRow row in dgvPrivileges.SelectedRows)
            {
                try
                {
                    // Reconstruct the privilege string from the row data
                    bool isSystemMode = btnTogglePrivilegeType?.Tag?.ToString() == "System";

                    if (isSystemMode)
                    {
                        // System privilege: Just the privilege name
                        var privilegeName = row.Cells["colObject"].Value?.ToString();
                        if (!string.IsNullOrEmpty(privilegeName))
                        {
                            bool withAdmin = (bool)(row.Cells["colGrantOption"].Value ?? false);
                            string privString = privilegeName;
                            if (withAdmin)
                                privString += " (WITH ADMIN OPTION)";
                            selectedPrivileges.Add(privString);
                        }
                    }
                    else
                    {
                        // Object privilege: Reconstruct from grid cells
                        var owner = row.Cells["colOwner"].Value?.ToString() ?? "";
                        var obj = row.Cells["colObject"].Value?.ToString() ?? "";
                        var privilege = row.Cells["colPrivilege"].Value?.ToString() ?? "";
                        var column = row.Cells["colColumns"].Value?.ToString() ?? "";
                        bool withGrant = (bool)(row.Cells["colGrantOption"].Value ?? false);

                        // Reconstruct the privilege string
                        string privString = $"{privilege} ON {owner}.{obj}";
                        if (!string.IsNullOrEmpty(column) && column != "(All columns)")
                            privString += $" ({column})";
                        if (withGrant)
                            privString += " (WITH GRANT OPTION)";

                        selectedPrivileges.Add(privString);
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[GetSelectedPrivileges] Error processing row: {ex.Message}");
                }
            }

            return selectedPrivileges;
        }

        /// <summary>
        /// Triggers revoke for selected privileges
        /// </summary>
        public void RevokeSelectedPrivileges()
        {
            var selectedPrivileges = GetSelectedPrivileges();

            if (selectedPrivileges.Count == 0)
            {
                MessageBox.Show("Please select at least one privilege to revoke", "Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var isSystemMode = btnTogglePrivilegeType?.Tag?.ToString() == "System";

            var eventArgs = new RevokePrivilegeEventArgs
            {
                PrivilegeStrings = selectedPrivileges,
                IsSystemPrivilege = isSystemMode
            };

            RevokeRequested?.Invoke(this, eventArgs);
        }
    }

    /// <summary>
    /// EventArgs for revoke privilege request
    /// </summary>
    public class RevokePrivilegeEventArgs : EventArgs
    {
        public List<string> PrivilegeStrings { get; set; } = new();
        public bool IsSystemPrivilege { get; set; }
    }
}
