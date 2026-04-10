using oracle_winform.ViewModels;
using oracle_winform.Models;
using oracle_winform.Types;
using oracle_winform.Components;

namespace oracle_winform.Forms
{
    public partial class RoleDetailForm : Form
    {
        private readonly RoleDetailViewModel _viewModel;
        private readonly IServiceProvider _serviceProvider;
        private bool _isDirty = false;

        // Event handlers as fields for proper cleanup
        private EventHandler? _grantRequestedHandler;
        private EventHandler? _revokeRequestedHandler;
        private EventHandler? _searchRequestedHandler;
        private EventHandler<string>? _objectTypeChangedHandler;
        private EventHandler<bool>? _showSystemObjectsChangedHandler;
        private EventHandler? _nextPageRequestedHandler;
        private EventHandler? _previousPageRequestedHandler;
        private EventHandler<DatabaseObject>? _objectSelectedHandler;
        private EventHandler? _dualListBoxChangedHandler;
        private EventHandler? _grantSystemPrivHandler;
        private EventHandler? _revokeSystemPrivHandler;
        private EventHandler? _nextSystemPrivilegesPageHandler;
        private EventHandler? _previousSystemPrivilegesPageHandler;

        public RoleDetailForm(RoleDetailViewModel viewModel, IServiceProvider serviceProvider, Role role)
        {
            InitializeComponent();
            _viewModel = viewModel;
            _serviceProvider = serviceProvider;
            _viewModel.Role = role;

            SetupDataBindings();
            SetupEvents();
            SetupColumnsUpdateListener();
            LoadData();
        }

        private void SetupDataBindings()
        {
            // Title
            lblTitle.DataBindings.Add("Text", _viewModel, nameof(_viewModel.Title));

            // General Tab
            chkHasPassword.DataBindings.Add("Checked", _viewModel, nameof(_viewModel.HasPassword), false, DataSourceUpdateMode.OnPropertyChanged);
            txtPassword.DataBindings.Add("Text", _viewModel, nameof(_viewModel.Password), false, DataSourceUpdateMode.OnPropertyChanged);

            // Users Tab - DualListBox with two-way binding
            SetupDualListBoxBinding();

            // Object Privileges Tab
            privilegePanel.DatabaseObjects = _viewModel.DatabaseObjects;
            privilegePanel.Privileges = _viewModel.Privileges;

            // System Privileges Tab
            systemPrivilegePanel.SystemPrivileges = _viewModel.SystemPrivileges;

            // Current Privileges Tab
            currentPrivilegesSummaryPanel.SetObjectPrivileges(_viewModel.DisplayObjectCurrentPrivilege);
            currentPrivilegesSummaryPanel.SetSystemPrivileges(_viewModel.DisplaySystemCurrentPrivilege);

            // Listen to ViewModel property changes
            _viewModel.PropertyChanged += OnViewModelPropertyChanged;

            // Listen to collection changes
            SetupCollectionChangedHandlers();
        }

        private void SetupDualListBoxBinding()
        {
            // ViewModel → Component
            dualListBoxUsers.AvailableItems = _viewModel.AvailableUsers;
            dualListBoxUsers.AssignedItems = _viewModel.AssignedUsers;
            dualListBoxUsers.AvailableTitle = "Available Users";
            dualListBoxUsers.AssignedTitle = "Users with this Role";

            // Component → ViewModel (when user clicks Assign/Revoke buttons)
            _dualListBoxChangedHandler = (s, e) =>
            {
                _isDirty = true;
                System.Diagnostics.Debug.WriteLine("[RoleDetailForm] DualListBox changed - Data is now dirty");
            };
            dualListBoxUsers.ItemsChanged += _dualListBoxChangedHandler;
        }

        private void OnViewModelPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(_viewModel.CurrentRoleInfo))
            {
                UpdateGeneralTabInfo();

                if (_viewModel.CurrentRoleInfo != null)
                {
                    _viewModel.LoadCurrentSystemPrivilegesFromCache();

                    systemPrivilegePanel.SetCurrentGrantedSystemPrivileges(_viewModel.DisplaySystemCurrentPrivilege);
                    currentPrivilegesSummaryPanel.SetObjectPrivileges(_viewModel.DisplayObjectCurrentPrivilege);
                    currentPrivilegesSummaryPanel.SetSystemPrivileges(_viewModel.DisplaySystemCurrentPrivilege);
                }
                else
                {
                    systemPrivilegePanel.ClearCurrentGrantedSystemPrivileges();
                    currentPrivilegesSummaryPanel.Clear();
                }
            }
            if (e.PropertyName == nameof(_viewModel.HasPassword))
            {
                txtPassword.Visible = _viewModel.HasPassword;
                _isDirty = true;
            }
            if (e.PropertyName == nameof(_viewModel.DisplayObjectCurrentPrivilege))
            {
                currentPrivilegesSummaryPanel.SetObjectPrivileges(_viewModel.DisplayObjectCurrentPrivilege);
            }
            if (e.PropertyName == nameof(_viewModel.DisplaySelectedObjectPrivileges))
            {
                privilegePanel.SetCurrentGrantedPrivileges(_viewModel.DisplaySelectedObjectPrivileges);
            }
            if (e.PropertyName == nameof(_viewModel.DisplaySystemCurrentPrivilege))
            {
                currentPrivilegesSummaryPanel.SetSystemPrivileges(_viewModel.DisplaySystemCurrentPrivilege);
            }
        }

        private async Task OnCurrentPrivilegeSummaryRevokeAsync(RevokePrivilegeEventArgs e)
        {
            try
            {
                if (e.IsSystemPrivilege)
                {
                    // Handle system privilege revoke for role
                    var systemPrivileges = new List<SystemPrivilegeItem>();
                    foreach (var privString in e.PrivilegeStrings)
                    {
                        var privilegeName = privString.Replace(" (WITH ADMIN OPTION)", "").Trim();
                        systemPrivileges.Add(new SystemPrivilegeItem { Name = privilegeName });
                    }

                    var result = MessageBox.Show(
                        $"Are you sure you want to revoke {systemPrivileges.Count} system privilege(s) from role '{_viewModel.Role?.Name}'?",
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
                    // Handle object privilege revoke for role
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
                        $"Are you sure you want to revoke {e.PrivilegeStrings.Count} privilege(s) from role '{_viewModel.Role?.Name}'?",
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
                System.Diagnostics.Debug.WriteLine($"[RoleDetailForm] Error revoking privileges: {ex.Message}");
            }
        }

        private void SetupCollectionChangedHandlers()
        {
            _viewModel.AvailableUsers.CollectionChanged += (s, e) =>
            {
                if (dualListBoxUsers.InvokeRequired)
                    dualListBoxUsers.Invoke(() => RefreshDualListBox());
                else
                    RefreshDualListBox();
            };

            _viewModel.AssignedUsers.CollectionChanged += (s, e) =>
            {
                if (dualListBoxUsers.InvokeRequired)
                    dualListBoxUsers.Invoke(() => RefreshDualListBox());
                else
                    RefreshDualListBox();
            };

            _viewModel.DatabaseObjects.CollectionChanged += (s, e) =>
            {
                if (privilegePanel.InvokeRequired)
                    privilegePanel.Invoke(() => privilegePanel.DatabaseObjects = _viewModel.DatabaseObjects);
            };

            _viewModel.SystemPrivileges.CollectionChanged += (s, e) =>
            {
                if (systemPrivilegePanel.InvokeRequired)
                    systemPrivilegePanel.Invoke(() => systemPrivilegePanel.SystemPrivileges = _viewModel.SystemPrivileges);
            };
        }

        private void RefreshDualListBox()
        {
            dualListBoxUsers.AvailableItems = _viewModel.AvailableUsers;
            dualListBoxUsers.AssignedItems = _viewModel.AssignedUsers;
        }

        private void SetupEvents()
        {
            // Hide grant option for roles (roles don't support WITH GRANT OPTION)
            privilegePanel.ShowGrantOption = false;

            if (currentPrivilegesSummaryPanel != null)
            {
                currentPrivilegesSummaryPanel.RevokeRequested += async (s, e) => await OnCurrentPrivilegeSummaryRevokeAsync(e);
            }

            // Store handlers as fields
            _grantRequestedHandler = async (s, e) => await OnGrantPrivilegesAsync();
            _revokeRequestedHandler = async (s, e) => await OnRevokePrivilegesAsync();
            _searchRequestedHandler = async (s, e) => await OnPrivilegePanelSearchAsync();
            _objectTypeChangedHandler = async (s, type) => await OnPrivilegePanelFilterChangedAsync();
            _showSystemObjectsChangedHandler = async (s, show) => await OnPrivilegePanelFilterChangedAsync();
            _nextPageRequestedHandler = async (s, e) => await OnPrivilegePanelNextPageAsync();
            _previousPageRequestedHandler = async (s, e) => await OnPrivilegePanelPreviousPageAsync();
            _objectSelectedHandler = OnPrivilegePanelObjectSelected;
            _grantSystemPrivHandler = async (s, e) => await OnGrantSystemPrivilegesAsync();
            _revokeSystemPrivHandler = async (s, e) => await OnRevokeSystemPrivilegesAsync();
            _nextSystemPrivilegesPageHandler = async (s, e) => await OnSystemPrivilegesNextPageAsync();
            _previousSystemPrivilegesPageHandler = async (s, e) => await OnSystemPrivilegesPreviousPageAsync();

            // Subscribe
            privilegePanel.GrantRequested += _grantRequestedHandler;
            privilegePanel.RevokeRequested += _revokeRequestedHandler;
            privilegePanel.SearchRequested += _searchRequestedHandler;
            privilegePanel.ObjectTypeChanged += _objectTypeChangedHandler;
            privilegePanel.ShowSystemObjectsChanged += _showSystemObjectsChangedHandler;
            privilegePanel.NextPageRequested += _nextPageRequestedHandler;
            privilegePanel.PreviousPageRequested += _previousPageRequestedHandler;
            privilegePanel.ObjectSelected += _objectSelectedHandler;

            systemPrivilegePanel.GrantRequested += _grantSystemPrivHandler;
            systemPrivilegePanel.RevokeRequested += _revokeSystemPrivHandler;
            systemPrivilegePanel.NextPageRequested += _nextSystemPrivilegesPageHandler;
            systemPrivilegePanel.PreviousPageRequested += _previousSystemPrivilegesPageHandler;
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
            System.Diagnostics.Debug.WriteLine($"[RoleDetailForm] Object selected: {obj.Name}");
            _viewModel.SelectedDatabaseObject = obj;

            if (privilegePanel.InvokeRequired)
                privilegePanel.Invoke(() => privilegePanel.SetCurrentGrantedPrivileges(_viewModel.DisplaySelectedObjectPrivileges));
            else
                privilegePanel.SetCurrentGrantedPrivileges(_viewModel.DisplaySelectedObjectPrivileges);
        }

        private void SetupColumnsUpdateListener()
        {
            _viewModel.CurrentColumns.CollectionChanged += (s, e) =>
            {
                System.Diagnostics.Debug.WriteLine($"[RoleDetailForm] CurrentColumns changed, count: {_viewModel.CurrentColumns.Count}");

                if (privilegePanel.InvokeRequired)
                    privilegePanel.Invoke(() => privilegePanel.UpdateColumns(_viewModel.CurrentColumns.ToList()));
                else
                    privilegePanel.UpdateColumns(_viewModel.CurrentColumns.ToList());
            };
        }

        private async void LoadData()
        {
            System.Diagnostics.Debug.WriteLine("[RoleDetailForm] LoadData - START");

            try
            {
                await _viewModel.LoadRoleDetailAsync();
                await _viewModel.LoadUsersDataAsync();

                UpdateGeneralTabInfo();
                RefreshAllComponents();

                _isDirty = false; // Reset dirty flag after initial load
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load data: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            System.Diagnostics.Debug.WriteLine("[RoleDetailForm] LoadData - END");
        }

        private void RefreshAllComponents()
        {
            System.Diagnostics.Debug.WriteLine("[RoleDetailForm] RefreshAllComponents");

            RefreshDualListBox();

            if (_viewModel.SystemPrivileges.Count > 0)
            {
                systemPrivilegePanel.SystemPrivileges = _viewModel.SystemPrivileges;
            }
            systemPrivilegePanel.UpdatePaginationInfo(_viewModel.SystemPrivilegesCurrentPage, _viewModel.SystemPrivilegesTotalPages);

            if (_viewModel.DatabaseObjects.Count > 0)
            {
                privilegePanel.DatabaseObjects = _viewModel.DatabaseObjects;
                privilegePanel.Privileges = _viewModel.Privileges;
                privilegePanel.UpdatePageInfo(_viewModel.ObjectsCurrentPage, _viewModel.ObjectsTotalPages);
                privilegePanel.SetCurrentGrantedPrivileges(_viewModel.DisplayObjectCurrentPrivilege);
            }

            if (_viewModel.CurrentRoleInfo != null)
            {
                systemPrivilegePanel.SetCurrentGrantedSystemPrivileges(_viewModel.DisplaySystemCurrentPrivilege);
                currentPrivilegesSummaryPanel.SetObjectPrivileges(_viewModel.DisplayObjectCurrentPrivilege);
                currentPrivilegesSummaryPanel.SetSystemPrivileges(_viewModel.DisplaySystemCurrentPrivilege);
            }
            else
            {
                systemPrivilegePanel.ClearCurrentGrantedSystemPrivileges();
                currentPrivilegesSummaryPanel.Clear();
            }
        }

        private async Task OnSystemPrivilegesNextPageAsync()
        {
            await _viewModel.NextSystemPrivilegesPageAsync();
            systemPrivilegePanel.UpdatePaginationInfo(_viewModel.SystemPrivilegesCurrentPage, _viewModel.SystemPrivilegesTotalPages);
        }

        private async Task OnSystemPrivilegesPreviousPageAsync()
        {
            await _viewModel.PreviousSystemPrivilegesPageAsync();
            systemPrivilegePanel.UpdatePaginationInfo(_viewModel.SystemPrivilegesCurrentPage, _viewModel.SystemPrivilegesTotalPages);
        }

        private void UpdateGeneralTabInfo()
        {
            if (_viewModel.CurrentRoleInfo != null)
            {
                lblCreatedValue.Text = _viewModel.Role?.CreatedFormatted ?? "N/A";
                lblUsersValue.Text = _viewModel.CurrentRoleInfo.UserCount.ToString();
                lblSysPrivsValue.Text = _viewModel.CurrentRoleInfo.SysPrivCount.ToString();
                lblObjPrivsValue.Text = _viewModel.CurrentRoleInfo.ObjPrivCount.ToString();
            }
        }

        private void ChkHasPassword_CheckedChanged(object? sender, EventArgs e)
        {
            txtPassword.Visible = chkHasPassword.Checked;
            _isDirty = true;
        }

        private async void BtnSave_Click(object? sender, EventArgs e)
        {
            btnSave.Enabled = false;
            btnSave.Text = "Saving...";

            try
            {
                await SaveChangesAsync();
                MessageBox.Show("Changes saved successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                _isDirty = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save changes: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSave.Enabled = true;
                btnSave.Text = "Save Changes";
            }
        }

        private async Task SaveChangesAsync()
        {
            await _viewModel.SaveAllChangesAsync();
        }

        private async void BtnDrop_Click(object? sender, EventArgs e)
        {
            var result = MessageBox.Show(
                $"Are you sure you want to drop role '{_viewModel.Role?.Name}'?\n\nThis action cannot be undone!",
                "Confirm Drop Role",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    await _viewModel.DropRoleAsync();
                    MessageBox.Show("Role dropped successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _isDirty = false;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to drop role: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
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

                var selectedObject = privilegePanel.SelectedObject;
                
                await _viewModel.GrantPrivilegesAsync(selectedObject, checkedPrivileges, grantOptionPrivileges);
                MessageBox.Show("Privileges granted successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Update the privilege panel's selected object display using new property
                _viewModel.LoadCurrentObjectPrivilegesFromCache(selectedObject);

                // Refresh after grant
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

                var result = MessageBox.Show(
                    $"Are you sure you want to revoke {checkedPrivileges.Count} privilege(s)?",
                    "Confirm Revoke",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    var selectedObject = privilegePanel.SelectedObject;
                    
                    await _viewModel.RevokePrivilegesAsync(selectedObject, checkedPrivileges);
                    MessageBox.Show("Privileges revoked successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    _viewModel.LoadCurrentObjectPrivilegesFromCache(selectedObject);

                    // Refresh after revoke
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


                // Refresh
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

                System.Diagnostics.Debug.WriteLine($"[RoleDetailForm] Revoking {checkedPrivileges.Count} system privileges");

                await _viewModel.RevokeSystemPrivilegesAsync(checkedPrivileges);

                MessageBox.Show($"Revoked {checkedPrivileges.Count} system privilege(s) successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);


                // Refresh
                systemPrivilegePanel.ClearSelections();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to revoke system privileges: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_isDirty && e.CloseReason == CloseReason.UserClosing)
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

            if (!e.Cancel)
            {
                // Unsubscribe all events FIRST
                CleanupEventHandlers();

                // Hide form immediately to prevent rendering issues
                this.Hide();
            }

            base.OnFormClosing(e);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            System.Diagnostics.Debug.WriteLine("[RoleDetailForm] Form closed - final cleanup");

            // ✅ Final cleanup after form is closed
            ResetPanels();

            base.OnFormClosed(e);
        }

        private void ResetPanels()
        {
            System.Diagnostics.Debug.WriteLine("[RoleDetailForm] Resetting panels...");

            try
            {
                // ✅ Clear ViewModel collections
                if (_viewModel != null)
                {
                    _viewModel.DatabaseObjects?.Clear();
                    _viewModel.Privileges?.Clear();
                    _viewModel.SystemPrivileges?.Clear();
                    _viewModel.CurrentColumns?.Clear();
                    _viewModel.AvailableUsers?.Clear();
                    _viewModel.AssignedUsers?.Clear();
                    _viewModel.DisplayObjectCurrentPrivilege?.Clear();
                    _viewModel.SelectedDatabaseObject = null;
                }

                // ✅ Reset privilege panel
                if (privilegePanel != null && !privilegePanel.IsDisposed)
                {
                    privilegePanel.Reset();
                    privilegePanel.ClearCurrentPrivileges();
                }

                // ✅ Reset system privilege panel
                if (systemPrivilegePanel != null && !systemPrivilegePanel.IsDisposed)
                {
                    try
                    {
                        systemPrivilegePanel.ClearSelections();
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"[RoleDetailForm] Warning: Could not reset systemPrivilegePanel: {ex.Message}");
                    }
                }

                // ✅ Reset DualListBox
                if (dualListBoxUsers != null && !dualListBoxUsers.IsDisposed)
                {
                    dualListBoxUsers.AvailableItems = new System.Collections.ObjectModel.ObservableCollection<string>();
                    dualListBoxUsers.AssignedItems = new System.Collections.ObjectModel.ObservableCollection<string>();
                }

                System.Diagnostics.Debug.WriteLine("[RoleDetailForm] ✅ Panels reset successfully");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[RoleDetailForm] ❌ Error resetting panels: {ex.Message}");
            }
        }
        private void CleanupEventHandlers()
        {
            if (_grantRequestedHandler != null)
                privilegePanel.GrantRequested -= _grantRequestedHandler;

            if (_revokeRequestedHandler != null)
                privilegePanel.RevokeRequested -= _revokeRequestedHandler;

            if (_searchRequestedHandler != null)
                privilegePanel.SearchRequested -= _searchRequestedHandler;

            if (_objectTypeChangedHandler != null)
                privilegePanel.ObjectTypeChanged -= _objectTypeChangedHandler;

            if (_showSystemObjectsChangedHandler != null)
                privilegePanel.ShowSystemObjectsChanged -= _showSystemObjectsChangedHandler;

            if (_nextPageRequestedHandler != null)
                privilegePanel.NextPageRequested -= _nextPageRequestedHandler;

            if (_previousPageRequestedHandler != null)
                privilegePanel.PreviousPageRequested -= _previousPageRequestedHandler;

            if (_objectSelectedHandler != null)
                privilegePanel.ObjectSelected -= _objectSelectedHandler;

            if (_dualListBoxChangedHandler != null)
                dualListBoxUsers.ItemsChanged -= _dualListBoxChangedHandler;

            if (_grantSystemPrivHandler != null)
                systemPrivilegePanel.GrantRequested -= _grantSystemPrivHandler;

            if (_revokeSystemPrivHandler != null)
                systemPrivilegePanel.RevokeRequested -= _revokeSystemPrivHandler;

            if (_nextSystemPrivilegesPageHandler != null)
                systemPrivilegePanel.NextPageRequested -= _nextSystemPrivilegesPageHandler;

            if (_previousSystemPrivilegesPageHandler != null)
                systemPrivilegePanel.PreviousPageRequested -= _previousSystemPrivilegesPageHandler;

            if (_viewModel != null)
                _viewModel.PropertyChanged -= OnViewModelPropertyChanged;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
