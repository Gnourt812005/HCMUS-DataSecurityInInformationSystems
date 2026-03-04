using oracle_winform.ViewModels;
using oracle_winform.Models;
using oracle_winform.Types;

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
        private EventHandler? _saveRequestedHandler;
        private EventHandler? _dualListBoxChangedHandler;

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

            // Listen to ViewModel property changes
            _viewModel.PropertyChanged += OnViewModelPropertyChanged;

            // Listen to collection changes
            SetupCollectionChangedHandlers();
        }

        /// <summary>
        /// ✅ NEW: Two-way binding for DualListBox
        /// </summary>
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
            }
            if (e.PropertyName == nameof(_viewModel.HasPassword))
            {
                txtPassword.Visible = _viewModel.HasPassword;
                _isDirty = true;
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
            // Store handlers as fields
            _grantRequestedHandler = async (s, e) => await OnGrantPrivilegesAsync();
            _revokeRequestedHandler = async (s, e) => await OnRevokePrivilegesAsync();
            _searchRequestedHandler = async (s, e) => await OnPrivilegePanelSearchAsync();
            _objectTypeChangedHandler = async (s, type) => await OnPrivilegePanelFilterChangedAsync();
            _showSystemObjectsChangedHandler = async (s, show) => await OnPrivilegePanelFilterChangedAsync();
            _nextPageRequestedHandler = async (s, e) => await OnPrivilegePanelNextPageAsync();
            _previousPageRequestedHandler = async (s, e) => await OnPrivilegePanelPreviousPageAsync();
            _objectSelectedHandler = OnPrivilegePanelObjectSelected;
            _saveRequestedHandler = async (s, e) => await OnSaveSystemPrivilegesAsync();

            // Subscribe
            privilegePanel.GrantRequested += _grantRequestedHandler;
            privilegePanel.RevokeRequested += _revokeRequestedHandler;
            privilegePanel.SearchRequested += _searchRequestedHandler;
            privilegePanel.ObjectTypeChanged += _objectTypeChangedHandler;
            privilegePanel.ShowSystemObjectsChanged += _showSystemObjectsChangedHandler;
            privilegePanel.NextPageRequested += _nextPageRequestedHandler;
            privilegePanel.PreviousPageRequested += _previousPageRequestedHandler;
            privilegePanel.ObjectSelected += _objectSelectedHandler;

            systemPrivilegePanel.SaveRequested += _saveRequestedHandler;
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
            
            if (_viewModel.DatabaseObjects.Count > 0)
            {
                privilegePanel.DatabaseObjects = _viewModel.DatabaseObjects;
                privilegePanel.Privileges = _viewModel.Privileges;
                privilegePanel.UpdatePageInfo(_viewModel.ObjectsCurrentPage, _viewModel.ObjectsTotalPages);
            }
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
            if (!ValidateChanges())
                return;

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

        /// <summary>
        /// ✅ NEW: Validation before save
        /// </summary>
        private bool ValidateChanges()
        {
            // Validate password if required
            if (chkHasPassword.Checked && string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Password is required when 'Has Password' is checked.", 
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return false;
            }

            if (chkHasPassword.Checked && txtPassword.Text.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters long.", 
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return false;
            }

            return true;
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
                // ✅ FIXED: Returns List<PrivilegeItem> now
                var checkedPrivileges = privilegePanel.GetCheckedPrivileges();
                var withGrantOption = privilegePanel.GetWithGrantOption();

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

                await _viewModel.GrantPrivilegesAsync(privilegePanel.SelectedObject, checkedPrivileges, withGrantOption);
                MessageBox.Show("Privileges granted successfully!", "Success", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                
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
                // ✅ FIXED: Returns List<PrivilegeItem> now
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
                    await _viewModel.RevokePrivilegesAsync(privilegePanel.SelectedObject, checkedPrivileges);
                    MessageBox.Show("Privileges revoked successfully!", "Success", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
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

        private async Task OnSaveSystemPrivilegesAsync()
        {
            try
            {
                // ✅ FIXED: Get data from component
                var checkedPrivileges = systemPrivilegePanel.GetCheckedPrivileges();
                var withAdminOption = systemPrivilegePanel.GetWithAdminOption();

                System.Diagnostics.Debug.WriteLine($"[RoleDetailForm] Saving {checkedPrivileges.Count} system privileges, WithAdmin: {withAdminOption}");

                await _viewModel.SaveSystemPrivilegesAsync();
                MessageBox.Show("System privileges saved successfully!", "Success", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save system privileges: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // ✅ Prompt if data is dirty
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

            // Unsubscribe all events
            CleanupEventHandlers();
            
            base.OnFormClosing(e);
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
            
            if (_saveRequestedHandler != null)
                systemPrivilegePanel.SaveRequested -= _saveRequestedHandler;
            
            if (_dualListBoxChangedHandler != null)
                dualListBoxUsers.ItemsChanged -= _dualListBoxChangedHandler;

            if (_viewModel != null)
                _viewModel.PropertyChanged -= OnViewModelPropertyChanged;
        }
    }
}
