using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using oracle_access_control.Models;
using oracle_access_control.Views.Components;
using oracle_access_control.Services;
using System.Collections.ObjectModel;

namespace oracle_access_control.ViewModels
{
    [QueryProperty(nameof(Role), "Role")]
    public partial class RoleDetailViewModel : BaseViewModel
    {
        private readonly IRoleService _roleService;
        private readonly IMetadataService _metadataService;
        private readonly IPrivilegeService _privilegeService;
        private bool _isLoading = false;

        [ObservableProperty]
        private Role? _role;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsGeneralTabActive), nameof(IsUsersTabActive), nameof(IsPrivilegesTabActive))]
        private string _selectedTab;

        [ObservableProperty]
        private string _password = String.Empty;

        [ObservableProperty]
        private bool _hasPassword = false;

        [ObservableProperty]
        private ObservableCollection<string> _availableUsers = new();

        [ObservableProperty]
        private ObservableCollection<string> _assignedUsers = new();

        [ObservableProperty]
        private ObservableCollection<DatabaseObject> _databaseObjects = new();

        [ObservableProperty]
        private ObservableCollection<PrivilegeItem> _privileges = new();

        [ObservableProperty]
        private ObservableCollection<string> _currentPrivileges = new();

        [ObservableProperty]
        private ObservableCollection<ColumnItem> _currentColumns = new();

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsColumnPermissionsEnabled))]
        private DatabaseObject? _selectedDatabaseObject;

        // Dictionary: Key = ObjectName, Value = (Privileges, Columns, IsColumnLevel)
        private Dictionary<string, (List<string> Privileges, List<string> Columns, bool IsColumnLevel)> _pendingGrants = new();

        private Dictionary<string, List<string>> _existingPrivileges = new();

        private bool _isSyncingPrivileges = false;

        public bool IsGeneralTabActive => SelectedTab == "General";
        public bool IsUsersTabActive => SelectedTab == "Users";
        public bool IsPrivilegesTabActive => SelectedTab == "Privileges";

        public bool IsColumnPermissionsEnabled
        {
            get
            {
                var selectChecked = Privileges.FirstOrDefault(p => p.Name == "SELECT")?.IsChecked ?? false;
                var updateChecked = Privileges.FirstOrDefault(p => p.Name == "UPDATE")?.IsChecked ?? false;
                return (selectChecked || updateChecked) && SelectedDatabaseObject != null;
            }
        }

        public RoleDetailViewModel(IRoleService roleService, IMetadataService metadataService, IPrivilegeService privilegeService)
        {
            _roleService = roleService;
            _metadataService = metadataService;
            _privilegeService = privilegeService;

            Title = "Role Details";
            _selectedTab = "General";
        }

        partial void OnRoleChanged(Role? value)
        {
            if (value != null)
            {
                Title = $"Role: {value.Name}";
                HasPassword = value.HasPassword;
                _ = LoadRoleDetailAsync();
            }
        }

        partial void OnSelectedDatabaseObjectChanged(DatabaseObject? value)
        {
            OnPropertyChanged(nameof(IsColumnPermissionsEnabled));

            if (value != null)
            {
                _ = LoadTableColumnsAsync(value.Name);
                _ = UpdatePrivilegeCheckboxesForSelectedObject();
            }
            else
            {
                CurrentColumns.Clear();

                // Uncheck all privileges when no object is selected
                foreach (var privilege in Privileges)
                {
                    privilege.IsChecked = false;
                }
            }
        }

        private async Task LoadRoleDetailAsync()
        {
            if (Role == null || _isLoading) return;

            try
            {
                IsBusy = true;
                _isLoading = true;

                await LoadUsersDataAsync();
                await LoadPrivilegesData();
                await LoadCurrentPrivilegesAsync();
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", $"Failed to load role details: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
                _isLoading = false;
            }
        }

        [RelayCommand]
        private void SelectTab(string tabName)
        {
            SelectedTab = tabName;
        }

        [RelayCommand]
        private async Task SaveAsync()
        {
            if (Role == null) return;

            try
            {
                IsBusy = true;
                var successMessages = new List<string>();

                // 1. Save Password changes (General Tab)
                var passwordChanged = await HandlePasswordChangesAsync();
                if (passwordChanged)
                {
                    successMessages.Add("Password configuration updated");
                }

                // 2. Save User Assignments (Users Tab)
                var userChanges = await SaveUserAssignmentsAsync();
                if (userChanges.GrantCount > 0 || userChanges.RevokeCount > 0)
                {
                    successMessages.Add($"Users: +{userChanges.GrantCount} granted, -{userChanges.RevokeCount} revoked");
                }

                // 3. Save Privileges (Privileges Tab)
                var privilegeCount = await SavePrivilegesAsync();
                if (privilegeCount > 0)
                {
                    successMessages.Add($"{privilegeCount} privileges changes");
                }

                // Reload data after saving
                await LoadRoleDetailAsync();

                _pendingGrants.Clear();

                // Show success message
                if (successMessages.Any())
                {
                    await Shell.Current.DisplayAlertAsync(
                        "Success",
                        "Changes saved successfully:\n• " + string.Join("\n• ", successMessages),
                        "OK");
                }
                else
                {
                    await Shell.Current.DisplayAlertAsync("Info", "No changes to save", "OK");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] Error saving changes: {ex.Message}");
                await Shell.Current.DisplayAlertAsync("Error", $"Failed to save changes: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task DropAsync()
        {
            if (Role == null) return;

            var confirm = await Shell.Current.DisplayAlertAsync(
                "Confirm Delete",
                $"Are you sure you want to drop role '{Role.Name}'? This action cannot be undone.",
                "Delete",
                "Cancel");

            if (!confirm) return;

            try
            {
                IsBusy = true;
                await _roleService.DeleteRoleAsync(Role.Name);

                await Shell.Current.DisplayAlertAsync("Success", $"Role '{Role.Name}' dropped successfully", "OK");
                await Shell.Current.GoToAsync("..");
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", $"Failed to drop role: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        // =============================================================================
        // AUTO-SAVE TO PENDING GRANTS
        // =============================================================================
        private void SaveCurrentSelectionToPendingGrants()
        {
            if (_isSyncingPrivileges || SelectedDatabaseObject == null)
                return;

            var selectedPrivileges = Privileges.Where(p => p.IsChecked).Select(p => p.Name).ToList();
            
            // If no privileges selected, remove from pending grants
            if (!selectedPrivileges.Any())
            {
                _pendingGrants.Remove(SelectedDatabaseObject.Name);
                System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] Removed {SelectedDatabaseObject.Name} from pending grants (no privileges selected)");
                return;
            }

            // Check if column-level privileges
            var selectChecked = Privileges.FirstOrDefault(p => p.Name == "SELECT")?.IsChecked ?? false;
            var updateChecked = Privileges.FirstOrDefault(p => p.Name == "UPDATE")?.IsChecked ?? false;
            var selectedColumns = CurrentColumns.Where(c => c.IsChecked).Select(c => c.Name).ToList();
            bool isColumnLevel = (selectChecked || updateChecked) && selectedColumns.Any();

            // Store in dictionary
            _pendingGrants[SelectedDatabaseObject.Name] = (selectedPrivileges, selectedColumns, isColumnLevel);
        }

        // =============================================================================
        // PRIVILEGE PARSING & AUTO-CHECK
        // =============================================================================
        private (string PrivilegeType, string ObjectName)? ParsePrivilegeString(string privilegeSql)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(privilegeSql))
                    return null;

                var parts = privilegeSql.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                // Minimum format: "PRIVILEGE ON OBJECT" = 3 parts
                if (parts.Length < 3)
                    return null;

                // Find "ON" keyword
                int onIndex = Array.FindIndex(parts, p => p.Equals("ON", StringComparison.OrdinalIgnoreCase));
                if (onIndex < 0 || onIndex == 0 || onIndex + 1 >= parts.Length)
                    return null;

                // Extract privilege type (before ON)
                var privilegeType = parts[onIndex - 1].ToUpper();

                // Extract object name (after ON)
                var objectName = parts[onIndex + 1];

                return (privilegeType, objectName);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] Failed to parse privilege string: '{privilegeSql}'. Error: {ex.Message}");
                return null;
            }
        }

        private async Task UpdatePrivilegeCheckboxesForSelectedObject()
        {
            if (SelectedDatabaseObject == null || Role == null)
                return;

            try
            {
                _isSyncingPrivileges = true;

                // Get current privileges
                var privileges = await _metadataService.GetExistingPrivilegesAsync(Role.Name);

                // Find privileges for the selected object
                var objectPrivileges = new List<string>();

                foreach (var priv in privileges)
                {
                    var parsed = ParsePrivilegeString(priv.PrivilegeSql);
                    if (parsed != null && parsed.Value.ObjectName == SelectedDatabaseObject.Name)
                    {
                        objectPrivileges.Add(parsed.Value.PrivilegeType);
                    }
                }

                // Update checkboxes without triggering property changed events
                foreach (var privilege in Privileges)
                {
                    // Temporarily unsubscribe to avoid triggering auto-save
                    privilege.PropertyChanged -= OnPrivilegeItemChanged;
                    privilege.IsChecked = objectPrivileges.Contains(privilege.Name);
                    privilege.PropertyChanged += OnPrivilegeItemChanged;
                }

                if (objectPrivileges.Any())
                {
                    System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] Auto-checked privileges for {SelectedDatabaseObject.Name}: {string.Join(", ", objectPrivileges)}");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] Failed to update privilege checkboxes: {ex.Message}");
            }
            finally
            {
                _isSyncingPrivileges = false;
            }
        }

        private void OnPrivilegeItemChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(PrivilegeItem.IsChecked))
            {
                OnPropertyChanged(nameof(IsColumnPermissionsEnabled));
                SaveCurrentSelectionToPendingGrants();
            }
        }

        private void OnColumnItemChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ColumnItem.IsChecked))
            {
                SaveCurrentSelectionToPendingGrants();
            }
        }

        // =============================================================================
        // DATA LOADING
        // =============================================================================

        private async Task LoadUsersDataAsync()
        {
            if (Role == null) return;

            try
            {
                var (availableUsers, assignedUsers) = await _roleService.GetRoleDetailAsync(Role.Name);

                AvailableUsers.Clear();
                foreach (var user in availableUsers)
                {
                    AvailableUsers.Add(user);
                }

                AssignedUsers.Clear();
                foreach (var user in assignedUsers)
                {
                    AssignedUsers.Add(user);
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", $"Failed to load users data: {ex.Message}", "OK");
            }
        }

        private async Task LoadPrivilegesData()
        {
            try
            {
                var dbObjects = await _metadataService.GetAllDatabaseObjectsAsync();

                DatabaseObjects.Clear();
                foreach (var obj in dbObjects)
                {
                    obj.PropertyChanged += (s, e) =>
                    {
                        if (e.PropertyName == nameof(DatabaseObject.IsSelected) && obj.IsSelected)
                        {
                            foreach (var other in DatabaseObjects.Where(o => o != obj && o.IsSelected))
                            {
                                other.IsSelected = false;
                            }
                            SelectedDatabaseObject = obj;
                        }
                    };

                    DatabaseObjects.Add(obj);
                }

                Privileges = new ObservableCollection<PrivilegeItem>
                {
                    new PrivilegeItem { Name = "SELECT", IsChecked = false },
                    new PrivilegeItem { Name = "INSERT", IsChecked = false },
                    new PrivilegeItem { Name = "UPDATE", IsChecked = false },
                    new PrivilegeItem { Name = "DELETE", IsChecked = false },
                    new PrivilegeItem { Name = "EXECUTE", IsChecked = false },
                    new PrivilegeItem { Name = "ALTER", IsChecked = false },
                    new PrivilegeItem { Name = "INDEX", IsChecked = false },
                    new PrivilegeItem { Name = "REFERENCES", IsChecked = false }
                };

                // Subscribe to privilege changes for auto-save and IsColumnPermissionsEnabled
                foreach (var privilege in Privileges)
                {
                    privilege.PropertyChanged += OnPrivilegeItemChanged;
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", $"Failed to load privileges data: {ex.Message}", "OK");
            }
        }

        private async Task LoadCurrentPrivilegesAsync()
        {
            if (Role == null) return;

            try
            {
                var privileges = await _metadataService.GetExistingPrivilegesAsync(Role.Name);

                CurrentPrivileges.Clear();
                _existingPrivileges.Clear();

                foreach (var priv in privileges)
                {
                    CurrentPrivileges.Add(priv.PrivilegeSql);

                    // Parse and store existing privileges by object
                    var parsed = ParsePrivilegeString(priv.PrivilegeSql);
                    if (parsed != null)
                    {
                        if (!_existingPrivileges.ContainsKey(parsed.Value.ObjectName))
                        {
                            _existingPrivileges[parsed.Value.ObjectName] = new List<string>();
                        }
                        _existingPrivileges[parsed.Value.ObjectName].Add(parsed.Value.PrivilegeType);
                    }
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", $"Failed to load current privileges: {ex.Message}", "OK");
            }
        }

        private async Task LoadTableColumnsAsync(string tableName)
        {
            try
            {
                IsBusy = true;

                var columns = await _metadataService.GetTableColumnsAsync(tableName);

                CurrentColumns.Clear();
                foreach (var column in columns)
                {
                    var columnItem = new ColumnItem
                    {
                        Name = column.Name,
                        IsChecked = false
                    };
                    
                    // Subscribe to column checkbox changes for auto-save
                    columnItem.PropertyChanged += OnColumnItemChanged;
                    
                    CurrentColumns.Add(columnItem);
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", $"Failed to load columns: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        // =============================================================================
        // PASSWORD MANAGEMENT
        // =============================================================================

        private async Task<bool> HandlePasswordChangesAsync()
        {
            if (Role == null) return false;

            try
            {
                if (HasPassword && !string.IsNullOrWhiteSpace(Password))
                {
                    if (!ValidatePassword(Password, out string validationError))
                    {
                        await Shell.Current.DisplayAlertAsync("Validation Error", validationError, "OK");
                        return false;
                    }

                    await _roleService.UpdateRolePasswordAsync(Role.Name, Password);
                    Password = string.Empty;
                    Role.HasPassword = true;
                    return true;
                }
                else if (HasPassword && string.IsNullOrWhiteSpace(Password))
                {
                    if (Role.HasPassword)
                    {
                        return false;
                    }
                }
                else if (!HasPassword)
                {
                    if (Role.HasPassword)
                    {
                        await _roleService.UpdateRolePasswordAsync(Role.Name, null);
                        Role.HasPassword = false;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }

                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] Error handling password: {ex.Message}");
                throw;
            }
        }

        private bool ValidatePassword(string password, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(password))
            {
                errorMessage = "Password cannot be empty";
                return false;
            }

            if (password.Length < 6)
            {
                errorMessage = "Password must be at least 6 characters long";
                return false;
            }

            return true;
        }

        // =============================================================================
        // USER ASSIGNMENTS
        // =============================================================================

        private async Task<(int GrantCount, int RevokeCount)> SaveUserAssignmentsAsync()
        {
            if (Role == null) return (0, 0);

            int grantCount = 0;
            int revokeCount = 0;

            var (availableUsersFromDb, assignedUsersFromDb) = await _roleService.GetRoleDetailAsync(Role.Name);

            var usersToGrant = AssignedUsers.Except(assignedUsersFromDb).ToList();
            var usersToRevoke = assignedUsersFromDb.Except(AssignedUsers).ToList();

            foreach (var username in usersToGrant)
            {
                try
                {
                    await _privilegeService.GrantRoleToUserAsync(username, Role.Name, withAdmin: false);
                    grantCount++;
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException($"Failed to grant role to {username}: {ex.Message}", ex);
                }
            }

            foreach (var username in usersToRevoke)
            {
                try
                {
                    await _privilegeService.RevokeRoleFromUserAsync(username, Role.Name);
                    revokeCount++;
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException($"Failed to revoke role from {username}: {ex.Message}", ex);
                }
            }

            return (grantCount, revokeCount);
        }

        // =============================================================================
        // PRIVILEGE GRANTS
        // =============================================================================

        private async Task<int> SavePrivilegesAsync()
        {
            if (Role == null) return 0;

            if (!_pendingGrants.Any() && !_existingPrivileges.Any())
                return 0;

            if (!_pendingGrants.Any())
            {
                System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] No pending changes, skipping privilege update");
                return 0;
            }

            int grantCount = 0;
            int revokeCount = 0;

            // 1. Handle GRANTS from pending grants
            foreach (var (objectName, (privileges, columns, isColumnLevel)) in _pendingGrants)
            {
                var existingPrivs = _existingPrivileges.GetValueOrDefault(objectName, new List<string>());

                try
                {
                    if (isColumnLevel && columns.Any())
                    {
                        // Grant column-level privileges
                        foreach (var column in columns)
                        {
                            foreach (var privilege in privileges.Where(p => p == "SELECT" || p == "UPDATE"))
                            {
                                System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] Granting {privilege} on {objectName}({column}) to {Role.Name}");
                                await _privilegeService.GrantColumnPrivilegeAsync(Role.Name, objectName, column, privilege);
                                grantCount++;
                            }
                        }
                    }
                    else
                    {
                        // Grant object-level privileges (only new ones)
                        var privilegesToGrant = privileges.Except(existingPrivs).ToList();
                        foreach (var privilege in privilegesToGrant)
                        {
                            System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] Granting {privilege} on {objectName} to {Role.Name}");
                            await _privilegeService.GrantObjectPrivilegeAsync(Role.Name, objectName, privilege, withGrant: false);
                            grantCount++;
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] Failed to grant privileges on {objectName}: {ex.Message}");
                    throw new InvalidOperationException($"Failed to grant privileges on {objectName}: {ex.Message}", ex);
                }
            }

            // 2. Handle REVOKES - CHỈ revoke cho objects có trong pending grants
            //    (tức là user đã chọn và thay đổi)
            foreach (var (objectName, (pendingPrivs, _, _)) in _pendingGrants)
            {
                var existingPrivs = _existingPrivileges.GetValueOrDefault(objectName, new List<string>());

                try
                {
                    // Find privileges to revoke (exist in DB but not in pending)
                    var privilegesToRevoke = existingPrivs.Except(pendingPrivs).ToList();

                    foreach (var privilege in privilegesToRevoke)
                    {
                        System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] Revoking {privilege} on {objectName} from {Role.Name}");
                        await _privilegeService.RevokeObjectPrivilegeAsync(Role.Name, objectName, privilege);
                        revokeCount++;
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] Failed to revoke privileges on {objectName}: {ex.Message}");
                    throw new InvalidOperationException($"Failed to revoke privileges on {objectName}: {ex.Message}", ex);
                }
            }

            System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] Successfully granted {grantCount} and revoked {revokeCount} privileges");
            return grantCount + revokeCount;
        }
    }
}
