using oracle_winform.Models;
using oracle_winform.ViewModels;
using oracle_winform.Services;
using oracle_winform.Types;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using oracle_winform.Components;
using System.Collections.ObjectModel;
using System.Linq;

namespace oracle_winform.Forms
{
    public partial class UserDetailForm : Form
    {
        private readonly UserDetailViewModel _viewModel;
        private readonly IServiceProvider _serviceProvider;
        private readonly IMetadataService _metadataService;
        private readonly IRoleService _roleService;
        private readonly IPrivilegeService _privilegeService;
        private ListBox lbAvailableRoles;
        private DataGridView dgvAssignedRoles;
        private Button btnGrantRole;
        private Button btnRevokeRole;
        private PrivilegeManagementPanel privilegePanel;
        private SystemPrivilegePanel systemPrivilegePanel;
        private CurrentPrivilegesSummaryPanel currentPrivilegesSummaryPanel;
        private bool _isGeneralDirty = false;
        private bool _isRolesDirty = false;

        public UserDetailForm(UserDetailViewModel viewModel, IServiceProvider serviceProvider, User user)
        {
            InitializeComponent();
            _viewModel = viewModel;
            _serviceProvider = serviceProvider;
            _metadataService = serviceProvider.GetRequiredService<IMetadataService>();
            _roleService = serviceProvider.GetRequiredService<IRoleService>();
            _privilegeService = serviceProvider.GetRequiredService<IPrivilegeService>();

            // Set User vào ViewModel
            _viewModel.User = user;

            LoadTablespacesAsync();
            SetupDataBindings();
            SetupEvents();

            // ✅ Setup Roles Tab và load data ngay
            SetupRolesTab();
            LoadRolesForUserAsync();

            // ✅ Setup Object Privileges Tab
            SetupObjectPrivilegesTab();

            // ✅ Setup System Privileges Tab
            SetupSystemPrivilegesTab();

            // ✅ Setup Current Privileges Tab
            SetupCurrentPrivilegesTab();
        }

        private async void LoadTablespacesAsync()
        {
            try
            {
                // Load default tablespaces
                var defaultTablespaces = await _metadataService.GetDefaultTablespacesAsync();
                cboDefaultTablespace.Items.Clear();
                foreach (var ts in defaultTablespaces)
                {
                    cboDefaultTablespace.Items.Add(ts);
                }

                // Load temporary tablespaces
                var tempTablespaces = await _metadataService.GetTemporaryTablespacesAsync();
                cboTempTablespace.Items.Clear();
                foreach (var ts in tempTablespaces)
                {
                    cboTempTablespace.Items.Add(ts);
                }

                // Set current values from ViewModel
                if (!string.IsNullOrEmpty(_viewModel.DefaultTablespace) && 
                    cboDefaultTablespace.Items.Contains(_viewModel.DefaultTablespace))
                {
                    cboDefaultTablespace.SelectedItem = _viewModel.DefaultTablespace;
                }

                if (!string.IsNullOrEmpty(_viewModel.TempTablespace) && 
                    cboTempTablespace.Items.Contains(_viewModel.TempTablespace))
                {
                    cboTempTablespace.SelectedItem = _viewModel.TempTablespace;
                }

                System.Diagnostics.Debug.WriteLine($"[UserDetailForm] Loaded {defaultTablespaces.Count} default, {tempTablespaces.Count} temporary tablespaces");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load tablespaces: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ============================================================================
        // ROLES TAB IMPLEMENTATION
        // ============================================================================

        /// <summary>
        /// Setup Roles Tab UI - Thay thế DualListBox bằng Layout (ListBox, Buttons, DataGridView)
        /// </summary>
        private void SetupRolesTab()
        {
            var panel = new TableLayoutPanel
            {
                Location = new Point(30, 30),
                Size = new Size(1000, 500),
                ColumnCount = 3,
                RowCount = 2,
            };

            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));

            // Labels
            panel.Controls.Add(new Label { Text = "Available Roles", Font = new Font("Segoe UI", 10F, FontStyle.Bold), AutoSize = true }, 0, 0);
            panel.Controls.Add(new Label { Text = "Assigned Roles", Font = new Font("Segoe UI", 10F, FontStyle.Bold), AutoSize = true }, 2, 0);

            // Left ListBox
            lbAvailableRoles = new ListBox { Dock = DockStyle.Fill, SelectionMode = SelectionMode.MultiExtended, Font = new Font("Segoe UI", 10F) };
            panel.Controls.Add(lbAvailableRoles, 0, 1);

            // Middle Buttons (Grant & Revoke)
            var pnlButtons = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(0, 150, 0, 0)
            };

            btnGrantRole = new Button { Text = ">>", Width = 80, Height = 40, Margin = new Padding(10) };
            btnRevokeRole = new Button { Text = "<<", Width = 80, Height = 40, Margin = new Padding(10) };

            pnlButtons.Controls.Add(btnGrantRole);
            pnlButtons.Controls.Add(btnRevokeRole);

            panel.Controls.Add(pnlButtons, 1, 1);

            // Right DataGridView
            dgvAssignedRoles = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToOrderColumns = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = new Font("Segoe UI", 10F)
            };

            dgvAssignedRoles.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                Name = "RoleName", 
                HeaderText = "Role Name", 
                ReadOnly = true 
            });

            dgvAssignedRoles.Columns.Add(new DataGridViewCheckBoxColumn 
            { 
                Name = "WithAdmin", 
                HeaderText = "With Admin Option",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader
            });

            // Event for CheckBox change inside DGV
            dgvAssignedRoles.CurrentCellDirtyStateChanged += (s, e) =>
            {
                if (dgvAssignedRoles.IsCurrentCellDirty)
                {
                    dgvAssignedRoles.CommitEdit(DataGridViewDataErrorContexts.Commit);
                }
            };

            dgvAssignedRoles.CellValueChanged += (s, e) => 
            {
                if (e.ColumnIndex == 1) _isRolesDirty = true; 
            };

            panel.Controls.Add(dgvAssignedRoles, 2, 1);
            tabRoles.Controls.Add(panel);

            // Button Click Events
            btnGrantRole.Click += BtnGrantRole_Click;
            btnRevokeRole.Click += BtnRevokeRole_Click;

            System.Diagnostics.Debug.WriteLine("[UserDetailForm] SetupRolesTab completed");
        }

        private void BtnGrantRole_Click(object? sender, EventArgs e)
        {
            if (lbAvailableRoles.SelectedItems.Count == 0) return;

            var itemsToMove = lbAvailableRoles.SelectedItems.Cast<string>().ToList();
            foreach (var item in itemsToMove)
            {
                lbAvailableRoles.Items.Remove(item);
                dgvAssignedRoles.Rows.Add(item, false); // Thêm vào DGV với mặc định Admin = false
            }
            _isRolesDirty = true;
            dgvAssignedRoles.Sort(dgvAssignedRoles.Columns["RoleName"], ListSortDirection.Ascending);
        }

        private void BtnRevokeRole_Click(object? sender, EventArgs e)
        {
            if (dgvAssignedRoles.SelectedRows.Count == 0) return;

            var rowsToRemove = dgvAssignedRoles.SelectedRows.Cast<DataGridViewRow>().ToList();
            foreach (var row in rowsToRemove)
            {
                var roleName = row.Cells["RoleName"].Value.ToString();
                if (!string.IsNullOrEmpty(roleName))
                {
                    lbAvailableRoles.Items.Add(roleName);
                }
                dgvAssignedRoles.Rows.Remove(row);
            }
            _isRolesDirty = true;

            // Xắp xếp lại lbAvailableRoles
            var sortedAvailable = lbAvailableRoles.Items.Cast<string>().OrderBy(x => x).ToList();
            lbAvailableRoles.Items.Clear();
            lbAvailableRoles.Items.AddRange(sortedAvailable.ToArray());
        }

        /// <summary>
        /// Load roles data từ database và populate vào Layout
        /// </summary>
        private async void LoadRolesForUserAsync()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[UserDetailForm] Loading roles for user: {_viewModel.Username}");

                // 1. Load TẤT CẢ roles trong database
                var (allRoles, _) = await _roleService.GetRolesAsync(search: null, page: 1, pageSize: 1000);

                // 2. Load roles hiện tại của user này
                var (userRoles, _) = await _roleService.GetUserRolesAsync(_viewModel.Username, search: null, page: 1, pageSize: 1000);

                // 3. Tạo HashSet
                var userRoleNames = userRoles.Select(ur => ur.RoleName).ToHashSet();

                var availableRoleNames = allRoles
                    .Where(r => !userRoleNames.Contains(r.Name))
                    .Select(r => r.Name)
                    .OrderBy(name => name)
                    .ToList();

                var assignedRoleNames = userRoles
                    .OrderBy(ur => ur.RoleName)
                    .ToList();

                // 4. Update UI
                lbAvailableRoles.Items.Clear();
                lbAvailableRoles.Items.AddRange(availableRoleNames.ToArray());

                dgvAssignedRoles.Rows.Clear();
                foreach (var role in assignedRoleNames)
                {
                    dgvAssignedRoles.Rows.Add(role.RoleName, role.HasAdminOption);
                }

                System.Diagnostics.Debug.WriteLine($"[UserDetailForm] Available: {availableRoleNames.Count}, Assigned: {assignedRoleNames.Count}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[UserDetailForm] Error loading roles: {ex.Message}");
                MessageBox.Show($"Failed to load roles: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ============================================================================
        // OBJECT PRIVILEGES TAB IMPLEMENTATION
        // ============================================================================

        private void SetupObjectPrivilegesTab()
        {
            privilegePanel = new PrivilegeManagementPanel
            {
                Location = new Point(20, 20),
                Size = new Size(tabObjectPrivileges.Width - 60, 900),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            // Bind collections
            privilegePanel.DatabaseObjects = _viewModel.DatabaseObjects;
            privilegePanel.Privileges = _viewModel.Privileges;

            // Subscribe to events
            privilegePanel.GrantRequested += async (s, e) => await OnGrantPrivilegesAsync();
            privilegePanel.RevokeRequested += async (s, e) => await OnRevokePrivilegesAsync();
            privilegePanel.SearchRequested += async (s, e) => await OnPrivilegePanelSearchAsync();
            privilegePanel.ObjectTypeChanged += async (s, type) => await OnPrivilegePanelFilterChangedAsync();
            privilegePanel.ShowSystemObjectsChanged += async (s, show) => await OnPrivilegePanelFilterChangedAsync();
            privilegePanel.NextPageRequested += async (s, e) => await OnPrivilegePanelNextPageAsync();
            privilegePanel.PreviousPageRequested += async (s, e) => await OnPrivilegePanelPreviousPageAsync();
            privilegePanel.ObjectSelected += OnPrivilegePanelObjectSelected;

            tabObjectPrivileges.Controls.Add(privilegePanel);

            // Listen to column changes
            _viewModel.CurrentColumns.CollectionChanged += (s, e) =>
            {
                if (privilegePanel.InvokeRequired)
                    privilegePanel.Invoke(() => privilegePanel.UpdateColumns(_viewModel.CurrentColumns.ToList()));
                else
                    privilegePanel.UpdateColumns(_viewModel.CurrentColumns.ToList());
            };

            // Listen to current privileges changes
            _viewModel.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(_viewModel.DisplayObjectCurrentPrivilege))
                {
                    if (privilegePanel.InvokeRequired)
                        privilegePanel.Invoke(() => privilegePanel.SetCurrentGrantedPrivileges(_viewModel.DisplayObjectCurrentPrivilege));
                    else
                        privilegePanel.SetCurrentGrantedPrivileges(_viewModel.DisplayObjectCurrentPrivilege);
                }
            };

            // Load initial data
            _ = _viewModel.LoadPrivilegesData();

            System.Diagnostics.Debug.WriteLine("[UserDetailForm] SetupObjectPrivilegesTab completed");
        }

        private async Task OnPrivilegePanelSearchAsync()
        {
            _viewModel.ObjectSearchText = privilegePanel.GetSearchText();
            await _viewModel.LoadPrivilegesData();
            privilegePanel.UpdatePageInfo(_viewModel.ObjectsCurrentPage, _viewModel.ObjectsTotalPages);
        }

        private async Task OnPrivilegePanelFilterChangedAsync()
        {
            _viewModel.SelectedObjectType = privilegePanel.GetSelectedObjectType();
            _viewModel.ShowSystemObjects = privilegePanel.GetShowSystemObjects();
            _viewModel.ObjectsCurrentPage = 1;
            await _viewModel.LoadPrivilegesData();
            privilegePanel.UpdatePageInfo(_viewModel.ObjectsCurrentPage, _viewModel.ObjectsTotalPages);
        }

        private async Task OnPrivilegePanelNextPageAsync()
        {
            if (_viewModel.ObjectsCurrentPage < _viewModel.ObjectsTotalPages)
            {
                _viewModel.ObjectsCurrentPage++;
                await _viewModel.LoadPrivilegesData();
                privilegePanel.UpdatePageInfo(_viewModel.ObjectsCurrentPage, _viewModel.ObjectsTotalPages);
            }
        }

        private async Task OnPrivilegePanelPreviousPageAsync()
        {
            if (_viewModel.ObjectsCurrentPage > 1)
            {
                _viewModel.ObjectsCurrentPage--;
                await _viewModel.LoadPrivilegesData();
                privilegePanel.UpdatePageInfo(_viewModel.ObjectsCurrentPage, _viewModel.ObjectsTotalPages);
            }
        }

        private void OnPrivilegePanelObjectSelected(object? sender, DatabaseObject obj)
        {
            System.Diagnostics.Debug.WriteLine($"[UserDetailForm] Object selected: {obj.Name}");
            _viewModel.SelectedDatabaseObject = obj;
        }

        private async Task OnGrantPrivilegesAsync()
        {
            try
            {
                var checkedPrivileges = privilegePanel.GetCheckedPrivileges();
                var grantOptionPrivileges = privilegePanel.GetGrantOptionPrivileges();

                if (checkedPrivileges.Count == 0)
                {
                    MessageBox.Show("Please select at least one privilege", "Info",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (privilegePanel.SelectedObject == null)
                {
                    MessageBox.Show("Please select a database object", "Info",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                await _viewModel.GrantPrivilegesAsync(privilegePanel.SelectedObject, checkedPrivileges, grantOptionPrivileges);
                MessageBox.Show("Privileges granted successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Refresh current privileges display
                if (privilegePanel.SelectedObject != null)
                {
                    // Reload from DB after grant
                    _viewModel.SelectedDatabaseObject = privilegePanel.SelectedObject;
                    await _viewModel.LoadCurrentObjectPrivilegesAsync(privilegePanel.SelectedObject);
                }

                await _viewModel.LoadPrivilegesData();
                privilegePanel.ClearSelections();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to grant privileges: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task OnRevokePrivilegesAsync()
        {
            try
            {
                var checkedPrivileges = privilegePanel.GetCheckedPrivileges();

                if (checkedPrivileges.Count == 0)
                {
                    MessageBox.Show("Please select at least one privilege to revoke", "Info",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (privilegePanel.SelectedObject == null)
                {
                    MessageBox.Show("Please select a database object", "Info",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var hasColumnPrivileges = checkedPrivileges.Any(p => p.SupportsColumnLevel && p.GrantedColumns != null && p.GrantedColumns.Count > 0);
                string warningMessage = $"Are you sure you want to revoke {checkedPrivileges.Count} privilege(s)?";

                if (hasColumnPrivileges)
                {
                    warningMessage += "\n\nWARNING: Revoking a privilege that has specific columns selected will revoke that privilege from the ENTIRE table and ALL its columns. Oracle does not support revoking privileges on specific columns.";
                }

                var result = MessageBox.Show(
                    warningMessage,
                    "Confirm Revoke",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    await _viewModel.RevokePrivilegesAsync(privilegePanel.SelectedObject, checkedPrivileges);
                    MessageBox.Show("Privileges revoked successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Refresh current privileges display
                    if (privilegePanel.SelectedObject != null)
                    {
                        _viewModel.SelectedDatabaseObject = privilegePanel.SelectedObject;
                        await _viewModel.LoadCurrentObjectPrivilegesAsync(privilegePanel.SelectedObject);
                    }

                    await _viewModel.LoadPrivilegesData();
                    privilegePanel.ClearSelections();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to revoke privileges: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ============================================================================
        // SYSTEM PRIVILEGES TAB IMPLEMENTATION (giống RoleDetailForm)
        // ============================================================================

        private void SetupSystemPrivilegesTab()
        {
            systemPrivilegePanel = new SystemPrivilegePanel
            {
                Location = new Point(20, 20),
                Size = new Size(tabSystemPrivileges.Width - 60, 700),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            systemPrivilegePanel.SystemPrivileges = _viewModel.SystemPrivileges;

            systemPrivilegePanel.GrantRequested += async (s, e) => await OnGrantSystemPrivilegesAsync();
            systemPrivilegePanel.RevokeRequested += async (s, e) => await OnRevokeSystemPrivilegesAsync();
            systemPrivilegePanel.NextPageRequested += async (s, e) => await OnSystemPrivilegeNextPageAsync();
            systemPrivilegePanel.PreviousPageRequested += async (s, e) => await OnSystemPrivilegePreviousPageAsync();

            tabSystemPrivileges.Controls.Add(systemPrivilegePanel);

            // Load data
            _ = LoadSystemPrivilegesAndRefreshAsync();

            System.Diagnostics.Debug.WriteLine("[UserDetailForm] SetupSystemPrivilegesTab completed");
        }

        // ============================================================================
        // CURRENT PRIVILEGES TAB IMPLEMENTATION
        // ============================================================================

        private void SetupCurrentPrivilegesTab()
        {
            currentPrivilegesSummaryPanel = new CurrentPrivilegesSummaryPanel
            {
                Dock = DockStyle.Fill
            };

            // Setup bindings
            currentPrivilegesSummaryPanel.SetObjectPrivileges(_viewModel.DisplayAllObjectCurrentPrivileges);
            currentPrivilegesSummaryPanel.SetSystemPrivileges(_viewModel.DisplaySystemCurrentPrivilege);

            // Subscribe to property changes
            _viewModel.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(_viewModel.DisplayAllObjectCurrentPrivileges))
                {
                    currentPrivilegesSummaryPanel.SetObjectPrivileges(_viewModel.DisplayAllObjectCurrentPrivileges);
                }
                if (e.PropertyName == nameof(_viewModel.DisplaySystemCurrentPrivilege))
                {
                    currentPrivilegesSummaryPanel.SetSystemPrivileges(_viewModel.DisplaySystemCurrentPrivilege);
                }
            };

            // Subscribe to revoke request
            currentPrivilegesSummaryPanel.RevokeRequested += async (s, e) => await OnCurrentPrivilegeSummaryRevokeAsync(e);

            tabCurrentPrivileges.Controls.Add(currentPrivilegesSummaryPanel);

            System.Diagnostics.Debug.WriteLine("[UserDetailForm] SetupCurrentPrivilegesTab completed");
        }

        private async Task OnCurrentPrivilegeSummaryRevokeAsync(RevokePrivilegeEventArgs e)
        {
            try
            {
                if (e.IsSystemPrivilege)
                {
                    // Handle system privilege revoke
                    var systemPrivileges = new List<SystemPrivilegeItem>();
                    foreach (var privString in e.PrivilegeStrings)
                    {
                        var privilegeName = privString.Replace(" (WITH ADMIN OPTION)", "").Trim();
                        systemPrivileges.Add(new SystemPrivilegeItem { Name = privilegeName });
                    }

                    var result = MessageBox.Show(
                        $"Are you sure you want to revoke {systemPrivileges.Count} system privilege(s)?",
                        "Confirm Revoke",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (result == DialogResult.Yes)
                    {
                        await _viewModel.RevokeSystemPrivilegesAsync(systemPrivileges);
                        MessageBox.Show($"Revoked {systemPrivileges.Count} system privilege(s) successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    // Handle object privilege revoke
                    // Since summary shows ALL privileges, we need to extract object info from privilege string
                    var objectPrivilegesToRevoke = new Dictionary<DatabaseObject, List<PrivilegeItem>>();

                    foreach (var privString in e.PrivilegeStrings)
                    {
                        // Parse "PRIVILEGE ON OWNER.TABLE (COLUMNS) (WITH GRANT OPTION)" format
                        var parts = privString.Split(" ON ", StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length >= 2)
                        {
                            var privilegeName = parts[0].Trim();
                            var objectPart = parts[1].Trim();

                            // Remove grant option if present
                            if (objectPart.Contains(" (WITH GRANT OPTION)", StringComparison.OrdinalIgnoreCase))
                            {
                                objectPart = objectPart.Replace(" (WITH GRANT OPTION)", "", StringComparison.OrdinalIgnoreCase).Trim();
                            }

                            // Remove column info if present
                            if (objectPart.Contains("("))
                            {
                                var parenIndex = objectPart.IndexOf("(");
                                objectPart = objectPart[..parenIndex].Trim();
                            }

                            // Parse OWNER.TABLE
                            var dotParts = objectPart.Split('.');
                            if (dotParts.Length == 2)
                            {
                                var owner = dotParts[0].Trim();
                                var objName = dotParts[1].Trim();

                                // Find or create DatabaseObject
                                var dbObject = new DatabaseObject { Owner = owner, Name = objName };

                                if (!objectPrivilegesToRevoke.ContainsKey(dbObject))
                                {
                                    objectPrivilegesToRevoke[dbObject] = new List<PrivilegeItem>();
                                }

                                objectPrivilegesToRevoke[dbObject].Add(new PrivilegeItem { Name = privilegeName });
                            }
                        }
                    }

                    if (objectPrivilegesToRevoke.Count == 0)
                    {
                        MessageBox.Show("Could not parse selected privileges", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    var result = MessageBox.Show(
                        $"Are you sure you want to revoke {e.PrivilegeStrings.Count} privilege(s)?",
                        "Confirm Revoke",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (result == DialogResult.Yes)
                    {
                        // Revoke privileges for each object
                        int totalRevoked = 0;
                        foreach (var kvp in objectPrivilegesToRevoke)
                        {
                            await _viewModel.RevokePrivilegesAsync(kvp.Key, kvp.Value);
                            totalRevoked += kvp.Value.Count;
                        }

                        MessageBox.Show($"Revoked {totalRevoked} privilege(s) successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to revoke privileges: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                System.Diagnostics.Debug.WriteLine($"[UserDetailForm] Error revoking privileges: {ex.Message}");
            }
        }



        private async Task LoadSystemPrivilegesAndRefreshAsync()
        {
            await _viewModel.LoadSystemPrivilegesAsync();
            systemPrivilegePanel.SetCurrentGrantedSystemPrivileges(_viewModel.DisplaySystemCurrentPrivilege);
            systemPrivilegePanel.UpdatePaginationInfo(_viewModel.SysPrivCurrentPage, _viewModel.SysPrivTotalPages);
        }

        private async Task OnSystemPrivilegeNextPageAsync()
        {
            await _viewModel.NextSystemPrivilegesPageAsync();
            systemPrivilegePanel.UpdatePaginationInfo(_viewModel.SysPrivCurrentPage, _viewModel.SysPrivTotalPages);
        }

        private async Task OnSystemPrivilegePreviousPageAsync()
        {
            await _viewModel.PreviousSystemPrivilegesPageAsync();
            systemPrivilegePanel.UpdatePaginationInfo(_viewModel.SysPrivCurrentPage, _viewModel.SysPrivTotalPages);
        }

        private async Task OnGrantSystemPrivilegesAsync()
        {
            try
            {
                var checkedPrivileges = systemPrivilegePanel.GetCheckedPrivileges();
                var withAdminOptions = systemPrivilegePanel.GetAdminOptionPrivileges();

                if (checkedPrivileges.Count == 0)
                {
                    MessageBox.Show("Please select at least one privilege to grant", "Info",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                await _viewModel.GrantSystemPrivilegesAsync(checkedPrivileges, withAdminOptions);

                MessageBox.Show($"Granted {checkedPrivileges.Count} system privilege(s) successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                systemPrivilegePanel.SetCurrentGrantedSystemPrivileges(_viewModel.DisplaySystemCurrentPrivilege);
                systemPrivilegePanel.UpdatePaginationInfo(_viewModel.SysPrivCurrentPage, _viewModel.SysPrivTotalPages);
                systemPrivilegePanel.ClearSelections();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to grant system privileges: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task OnRevokeSystemPrivilegesAsync()
        {
            try
            {
                var checkedPrivileges = systemPrivilegePanel.GetCheckedPrivileges();

                if (checkedPrivileges.Count == 0)
                {
                    MessageBox.Show("Please select at least one privilege to revoke", "Info",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var result = MessageBox.Show(
                    $"Are you sure you want to revoke {checkedPrivileges.Count} system privilege(s)?",
                    "Confirm Revoke",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result != DialogResult.Yes) return;

                await _viewModel.RevokeSystemPrivilegesAsync(checkedPrivileges);

                MessageBox.Show($"Revoked {checkedPrivileges.Count} system privilege(s) successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                systemPrivilegePanel.SetCurrentGrantedSystemPrivileges(_viewModel.DisplaySystemCurrentPrivilege);
                systemPrivilegePanel.UpdatePaginationInfo(_viewModel.SysPrivCurrentPage, _viewModel.SysPrivTotalPages);
                systemPrivilegePanel.ClearSelections();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to revoke system privileges: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ============================================================================
        // ROLES TAB IMPLEMENTATION
        // ============================================================================

        /// <summary>
        /// Save roles changes vào database
        /// </summary>
        private async Task SaveRolesChangesAsync()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[UserDetailForm] Saving roles changes for user: {_viewModel.Username}");

                // 1. Load roles hiện tại từ database
                var (currentRoles, _) = await _roleService.GetUserRolesAsync(_viewModel.Username, pageSize: 1000);
                var currentRoleNames = currentRoles.Select(r => r.RoleName).ToHashSet();

                // 2. Lấy roles từ DataGridView (roles user muốn có) kèm thèo tùy chọn Admin Option
                var desiredRoles = new Dictionary<string, bool>();
                foreach (DataGridViewRow row in dgvAssignedRoles.Rows)
                {
                    var roleName = row.Cells["RoleName"].Value?.ToString();
                    if (!string.IsNullOrEmpty(roleName))
                    {
                        bool withAdmin = false;
                        if (row.Cells["WithAdmin"].Value != null)
                        {
                            bool.TryParse(row.Cells["WithAdmin"].Value.ToString(), out withAdmin);
                        }
                        desiredRoles[roleName] = withAdmin;
                    }
                }

                var desiredRoleNames = desiredRoles.Keys.ToHashSet();

                // 3. Tìm roles cần GRANT (có trong desired nhưng không có trong current hoặc cần update admin option)
                // Lưu ý: Việc update admin_option trên role đã cấp đôi khi cần Grant lại với admin option.
                // Để đơn giản, ta cứ cấp cho tất cả các role xuất hiện trong desired (Oracle cho phép cấp lại để update option).
                // Tìm role hoàn toàn mới để so sánh số lượng
                var rolesToGrantNames = desiredRoleNames.Except(currentRoleNames).ToList();

                // 4. Tìm roles cần REVOKE (có trong current nhưng không có trong desired)
                var rolesToRevoke = currentRoleNames.Except(desiredRoleNames).ToList();

                System.Diagnostics.Debug.WriteLine($"[UserDetailForm] Changes detected - New Grant: {rolesToGrantNames.Count}, Revoke: {rolesToRevoke.Count}");

                // 5. Grant roles (cấp cả role mới lẫn role cũ vì có thể AdminOption đã bị thay đổi)
                foreach (var role in desiredRoles)
                {
                    var roleName = role.Key;
                    var withAdmin = role.Value;

                    // Lấy trạng thái hiện tại dưới DB của Role này
                    var currentRole = currentRoles.FirstOrDefault(r => r.RoleName == roleName);

                    // Nếu là Role mới, hoặc Role cũ nhưng trạng thái Admin_Option thay đổi
                    if (currentRole == null || currentRole.HasAdminOption != withAdmin)
                    {
                        // Nếu bỏ tick Admin Option của một Role đã có sẵn, Oracle KHÔNG THỂ chỉ "Revoke Admin Option"
                        // Chúng ta phải: Revoke Entire Role -> Grant lại Role đó kèm without Admin Option
                        if (currentRole != null && !withAdmin)
                        {
                            System.Diagnostics.Debug.WriteLine($"[UserDetailForm] Revoking old role {roleName} to re-grant without Admin Option");
                            await _privilegeService.RevokeRoleFromUserAsync(_viewModel.Username, roleName);
                        }

                        System.Diagnostics.Debug.WriteLine($"[UserDetailForm] Granting role: {roleName} with Admin Option: {withAdmin}");
                        await _privilegeService.GrantRoleToUserAsync(_viewModel.Username, roleName, withAdmin: withAdmin);
                    }
                }

                // 6. Revoke roles đã xóa
                foreach (var roleName in rolesToRevoke)
                {
                    System.Diagnostics.Debug.WriteLine($"[UserDetailForm] Revoking role: {roleName}");
                    await _privilegeService.RevokeRoleFromUserAsync(_viewModel.Username, roleName);
                }

                if (rolesToGrantNames.Count > 0 || rolesToRevoke.Count > 0 || desiredRoleNames.Count > 0)
                {
                    System.Diagnostics.Debug.WriteLine($"[UserDetailForm] ✅ Roles saved successfully: Updated {desiredRoles.Count} roles, -{rolesToRevoke.Count} revoked");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("[UserDetailForm] No role changes detected");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[UserDetailForm] Error saving roles: {ex.Message}");
                throw; // Re-throw để BtnSave_Click xử lý
            }
        }

        private void SetupDataBindings()
        {
            // ✅ Bind Title - Dùng PropertyChanged event thay vì lambda
            _viewModel.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(_viewModel.Username) || 
                    e.PropertyName == nameof(_viewModel.FormTitle))
                {
                    lblTitle.Text = _viewModel.FormTitle;
                }
            };
            lblTitle.Text = _viewModel.FormTitle; // Initial set

            // Bind Created Date
            lblCreatedValue.DataBindings.Add("Text", _viewModel, nameof(_viewModel.CreatedFormatted));

            // Bind Username (read-only)
            txtUsername.DataBindings.Add("Text", _viewModel, nameof(_viewModel.Username));

            // Bind ComboBoxes - Use SelectedItem binding
            var defaultTsBinding = new Binding("SelectedItem", _viewModel, nameof(_viewModel.DefaultTablespace), true, DataSourceUpdateMode.OnPropertyChanged);
            cboDefaultTablespace.DataBindings.Add(defaultTsBinding);

            var tempTsBinding = new Binding("SelectedItem", _viewModel, nameof(_viewModel.TempTablespace), true, DataSourceUpdateMode.OnPropertyChanged);
            cboTempTablespace.DataBindings.Add(tempTsBinding);

            // Password và ConfirmPassword KHÔNG bind (user nhập manual)
        }

        private void SetupEvents()
        {
            // Track text changes for dirty flag
            txtPassword.TextChanged += (s, e) => _isGeneralDirty = true;
            txtConfirmPassword.TextChanged += (s, e) => _isGeneralDirty = true;
            cboDefaultTablespace.SelectedIndexChanged += (s, e) => _isGeneralDirty = true;
            cboTempTablespace.SelectedIndexChanged += (s, e) => _isGeneralDirty = true;

            // Subscribe to ViewModel events
            _viewModel.ErrorOccurred += OnErrorOccurred;

            // ✅ Roles tab ItemsChanged đã subscribe trong SetupRolesTab()
            // dualListBoxRoles.ItemsChanged += (s, e) => _isDirty = true;
        }

        private void OnErrorOccurred(object? sender, string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void BtnSave_Click(object? sender, EventArgs e)
        {
            // ✅ Kiểm tra xem có thay đổi gì không
            if (!_isGeneralDirty && !_isRolesDirty)
            {
                MessageBox.Show("No changes to save.", "Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            btnSave.Enabled = false;
            btnSave.Text = "Saving...";

            try
            {
                bool generalSaved = false;
                bool rolesSaved = false;

                // ✅ 1. Save password và tablespaces (nếu có thay đổi)
                if (_isGeneralDirty)
                {
                    _viewModel.Password = txtPassword.Text;
                    _viewModel.ConfirmPassword = txtConfirmPassword.Text;
                    await _viewModel.SaveChangesAsync();
                    generalSaved = true;
                    _isGeneralDirty = false;

                    // Clear password fields sau khi save
                    txtPassword.Clear();
                    txtConfirmPassword.Clear();
                }

                // ✅ 2. Save roles changes (nếu có thay đổi)
                if (_isRolesDirty)
                {
                    await SaveRolesChangesAsync();
                    rolesSaved = true;
                    _isRolesDirty = false;
                }

                // ✅ 3. Hiển thị thông báo thành công
                MessageBox.Show($"User '{_viewModel.Username}' updated successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                System.Diagnostics.Debug.WriteLine($"[UserDetailForm] Save completed - General: {generalSaved}, Roles: {rolesSaved}");
            }
            catch (Exception ex)
            {
                // Error handling
                System.Diagnostics.Debug.WriteLine($"[UserDetailForm] Save error: {ex.Message}");
                MessageBox.Show($"Failed to save changes: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSave.Enabled = true;
                btnSave.Text = "Save Changes";
            }
        }

        private async void BtnDrop_Click(object? sender, EventArgs e)
        {
            var result = MessageBox.Show(
                $"Are you sure you want to drop user '{_viewModel.Username}'?\n\nThis action cannot be undone!",
                "Confirm Drop User",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    await _viewModel.DropUserAsync();

                    // ✅ Hiển thị success message
                    MessageBox.Show($"User '{_viewModel.Username}' dropped successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    _isGeneralDirty = false;
                    _isRolesDirty = false;
                    this.DialogResult = DialogResult.OK; // Signal success to parent
                    this.Close();
                }
                catch (Exception ex)
                {
                    // Error đã được handle qua event
                    System.Diagnostics.Debug.WriteLine($"[UserDetailForm] Drop error: {ex.Message}");
                }
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if ((_isGeneralDirty || _isRolesDirty) && e.CloseReason == CloseReason.UserClosing)
            {
                var result = MessageBox.Show(
                    "You have unsaved changes. Do you want to close without saving?",
                    "Unsaved Changes",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result != DialogResult.Yes)
                {
                    e.Cancel = true;
                    return;
                }
            }

            // Cleanup
            _viewModel.ErrorOccurred -= OnErrorOccurred;

            base.OnFormClosing(e);
        }
    }
}
