using oracle_winform.ViewModels;
using oracle_winform.Models;
using oracle_winform.Types;

namespace oracle_winform.Forms
{
    public partial class RoleDetailForm : Form
    {
        private readonly RoleDetailViewModel _viewModel;
        private readonly IServiceProvider _serviceProvider;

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

            // Users Tab - DualListBox
            dualListBoxUsers.AvailableItems = _viewModel.AvailableUsers;
            dualListBoxUsers.AssignedItems = _viewModel.AssignedUsers;
            dualListBoxUsers.AvailableTitle = "Available Users";
            dualListBoxUsers.AssignedTitle = "Users with this Role";

            // Object Privileges Tab
            privilegePanel.DatabaseObjects = _viewModel.DatabaseObjects;
            privilegePanel.Privileges = _viewModel.Privileges;

            // System Privileges Tab
            systemPrivilegePanel.SystemPrivileges = _viewModel.SystemPrivileges;

            // Listen to ViewModel property changes
            _viewModel.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(_viewModel.CurrentRoleInfo))
                {
                    UpdateGeneralTabInfo();
                }
                if (e.PropertyName == nameof(_viewModel.HasPassword))
                {
                    txtPassword.Visible = _viewModel.HasPassword;
                }
            };

            // Listen to collection changes to refresh components
            _viewModel.AvailableUsers.CollectionChanged += (s, e) =>
            {
                if (dualListBoxUsers.InvokeRequired)
                {
                    dualListBoxUsers.Invoke(() => RefreshDualListBox());
                }
                else
                {
                    RefreshDualListBox();
                }
            };

            _viewModel.AssignedUsers.CollectionChanged += (s, e) =>
            {
                if (dualListBoxUsers.InvokeRequired)
                {
                    dualListBoxUsers.Invoke(() => RefreshDualListBox());
                }
                else
                {
                    RefreshDualListBox();
                }
            };

            _viewModel.DatabaseObjects.CollectionChanged += (s, e) =>
            {
                if (privilegePanel.InvokeRequired)
                {
                    privilegePanel.Invoke(() => privilegePanel.DatabaseObjects = _viewModel.DatabaseObjects);
                }
            };

            _viewModel.SystemPrivileges.CollectionChanged += (s, e) =>
            {
                if (systemPrivilegePanel.InvokeRequired)
                {
                    systemPrivilegePanel.Invoke(() => systemPrivilegePanel.SystemPrivileges = _viewModel.SystemPrivileges);
                }
            };
        }

        private void RefreshDualListBox()
        {
            // Force DualListBox to refresh its internal ListBoxes
            dualListBoxUsers.AvailableItems = _viewModel.AvailableUsers;
            dualListBoxUsers.AssignedItems = _viewModel.AssignedUsers;
        }

        private void SetupEvents()
        {
            // Privilege Panel events
            privilegePanel.GrantRequested += async (s, e) => await OnGrantPrivilegesAsync();
            privilegePanel.RevokeRequested += async (s, e) => await OnRevokePrivilegesAsync();
            privilegePanel.SearchRequested += async (s, e) => await OnPrivilegePanelSearchAsync();
            privilegePanel.ObjectTypeChanged += async (s, type) => await OnPrivilegePanelFilterChangedAsync();
            privilegePanel.ShowSystemObjectsChanged += async (s, show) => await OnPrivilegePanelFilterChangedAsync();
            privilegePanel.NextPageRequested += async (s, e) => await OnPrivilegePanelNextPageAsync();
            privilegePanel.PreviousPageRequested += async (s, e) => await OnPrivilegePanelPreviousPageAsync();
            privilegePanel.ObjectSelected += OnPrivilegePanelObjectSelected;

            // System Privilege Panel events
            systemPrivilegePanel.SaveRequested += async (s, e) => await OnSaveSystemPrivilegesAsync();
        }

        private async Task OnPrivilegePanelSearchAsync()
        {
            _viewModel.ObjectSearchText = privilegePanel.GetSearchText();
            await _viewModel.LoadPrivilegesData();
            privilegePanel.UpdatePaginationInfo(_viewModel.ObjectsCurrentPage, _viewModel.ObjectsTotalPages);
        }

        private async Task OnPrivilegePanelFilterChangedAsync()
        {
            _viewModel.SelectedObjectType = privilegePanel.GetSelectedObjectType();
            _viewModel.ShowSystemObjects = privilegePanel.GetShowSystemObjects();
            _viewModel.ObjectsCurrentPage = 1; // Reset to page 1
            await _viewModel.LoadPrivilegesData();
            privilegePanel.UpdatePaginationInfo(_viewModel.ObjectsCurrentPage, _viewModel.ObjectsTotalPages);
        }

        private async Task OnPrivilegePanelNextPageAsync()
        {
            if (_viewModel.ObjectsCurrentPage < _viewModel.ObjectsTotalPages)
            {
                _viewModel.ObjectsCurrentPage++;
                await _viewModel.LoadPrivilegesData();
                privilegePanel.UpdatePaginationInfo(_viewModel.ObjectsCurrentPage, _viewModel.ObjectsTotalPages);
            }
        }

        private async Task OnPrivilegePanelPreviousPageAsync()
        {
            if (_viewModel.ObjectsCurrentPage > 1)
            {
                _viewModel.ObjectsCurrentPage--;
                await _viewModel.LoadPrivilegesData();
                privilegePanel.UpdatePaginationInfo(_viewModel.ObjectsCurrentPage, _viewModel.ObjectsTotalPages);
            }
        }

        private void OnPrivilegePanelObjectSelected(object? sender, DatabaseObject obj)
        {
            System.Diagnostics.Debug.WriteLine($"[RoleDetailForm] Object selected: {obj.Name}");
            _viewModel.SelectedDatabaseObject = obj;
        }

        private void SetupColumnsUpdateListener()
        {
            // Listen to CurrentColumns changes
            _viewModel.CurrentColumns.CollectionChanged += (s, e) =>
            {
                System.Diagnostics.Debug.WriteLine($"[RoleDetailForm] CurrentColumns changed, count: {_viewModel.CurrentColumns.Count}");
                
                // Marshal to UI thread
                if (privilegePanel.InvokeRequired)
                {
                    privilegePanel.Invoke(() => 
                    {
                        System.Diagnostics.Debug.WriteLine($"[RoleDetailForm] Updating columns on UI thread");
                        privilegePanel.UpdateColumns(_viewModel.CurrentColumns);
                    });
                }
                else
                {
                    privilegePanel.UpdateColumns(_viewModel.CurrentColumns);
                }
            };
        }

        private async void LoadData()
        {
            System.Diagnostics.Debug.WriteLine("[RoleDetailForm] LoadData - START");
            
            await _viewModel.LoadRoleDetailAsync();
            System.Diagnostics.Debug.WriteLine($"[RoleDetailForm] After LoadRoleDetailAsync - AvailableUsers: {_viewModel.AvailableUsers.Count}, AssignedUsers: {_viewModel.AssignedUsers.Count}");
            
            await _viewModel.LoadUsersDataAsync();
            System.Diagnostics.Debug.WriteLine($"[RoleDetailForm] After LoadUsersDataAsync - AvailableUsers: {_viewModel.AvailableUsers.Count}, AssignedUsers: {_viewModel.AssignedUsers.Count}");
            
            UpdateGeneralTabInfo();
            
            // Force refresh all components after data load
            RefreshAllComponents();
            
            System.Diagnostics.Debug.WriteLine("[RoleDetailForm] LoadData - END");
        }

        private void RefreshAllComponents()
        {
            System.Diagnostics.Debug.WriteLine("[RoleDetailForm] RefreshAllComponents");
            
            // Refresh DualListBox
            RefreshDualListBox();
            
            // Refresh System Privileges Panel
            if (_viewModel.SystemPrivileges.Count > 0)
            {
                System.Diagnostics.Debug.WriteLine($"[RoleDetailForm] SystemPrivileges count: {_viewModel.SystemPrivileges.Count}");
                systemPrivilegePanel.SystemPrivileges = _viewModel.SystemPrivileges;
            }
            
            // Refresh Privilege Panel
            if (_viewModel.DatabaseObjects.Count > 0)
            {
                System.Diagnostics.Debug.WriteLine($"[RoleDetailForm] DatabaseObjects count: {_viewModel.DatabaseObjects.Count}");
                privilegePanel.DatabaseObjects = _viewModel.DatabaseObjects;
                privilegePanel.Privileges = _viewModel.Privileges;
                privilegePanel.UpdatePaginationInfo(_viewModel.ObjectsCurrentPage, _viewModel.ObjectsTotalPages);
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
        }

        private async void BtnSave_Click(object? sender, EventArgs e)
        {
            btnSave.Enabled = false;
            btnSave.Text = "Saving...";

            try
            {
                await SaveChangesAsync();
                MessageBox.Show("Changes saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save changes: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSave.Enabled = true;
                btnSave.Text = "Save Changes";
            }
        }

        private async Task SaveChangesAsync()
        {
            // Call the unified save method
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
                    MessageBox.Show("Role dropped successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to drop role: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async Task OnGrantPrivilegesAsync()
        {
            try
            {
                var checkedPrivileges = privilegePanel.GetCheckedPrivileges();
                var withGrantOption = privilegePanel.GetWithGrantOption();

                if (checkedPrivileges.Count == 0)
                {
                    MessageBox.Show("Please select at least one privilege", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (privilegePanel.SelectedObject == null)
                {
                    MessageBox.Show("Please select a database object", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                await _viewModel.GrantPrivilegesAsync(privilegePanel.SelectedObject, checkedPrivileges, withGrantOption);
                MessageBox.Show("Privileges granted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to grant privileges: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task OnRevokePrivilegesAsync()
        {
            try
            {
                var checkedPrivileges = privilegePanel.GetCheckedPrivileges();

                if (checkedPrivileges.Count == 0)
                {
                    MessageBox.Show("Please select at least one privilege to revoke", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (privilegePanel.SelectedObject == null)
                {
                    MessageBox.Show("Please select a database object", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                    MessageBox.Show("Privileges revoked successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to revoke privileges: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task OnSaveSystemPrivilegesAsync()
        {
            try
            {
                await _viewModel.SaveSystemPrivilegesAsync();
                MessageBox.Show("System privileges saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save system privileges: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Cleanup event subscriptions
            privilegePanel.GrantRequested -= async (s, e) => await OnGrantPrivilegesAsync();
            privilegePanel.RevokeRequested -= async (s, e) => await OnRevokePrivilegesAsync();
            
            base.OnFormClosing(e);
        }
    }
}
