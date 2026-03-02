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
        private readonly IUserService _userService;
        private readonly IMetadataService _metadataService;
        private readonly IPrivilegeService _privilegeService;
        private bool _isLoading = false;

        [ObservableProperty]
        private Role? _role;

        [ObservableProperty]
        private RoleInfo? _currentRoleInfo;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsGeneralTabActive), nameof(IsUsersTabActive), 
                                  nameof(IsPrivilegesTabActive), nameof(IsSystemPrivilegesTabActive))]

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

        // Internal: Holds all columns for the selected object (used for generating wrappers)
        [ObservableProperty]
        private ObservableCollection<ColumnItem> _currentColumns = new();

        // UI: Dynamic groups of privileges with their specific column selections
        [ObservableProperty]
        private ObservableCollection<ColumnPrivilegeGroup> _columnPrivilegeGroups = new();

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsColumnPermissionsEnabled))]
        private DatabaseObject? _selectedDatabaseObject;

        // WITH GRANT OPTION features 
        [ObservableProperty]
        private bool _hasAnyPrivilegesSelected;

        [ObservableProperty]
        private bool _showWithGrantOptions;

        [ObservableProperty]
        private ObservableCollection<PrivilegeItem> _grantOptionPrivileges = new();

        // Pagination properties for database objects
        [ObservableProperty]
        private string _objectSearchText = string.Empty;

        [ObservableProperty]
        private int _objectsCurrentPage = 1;

        [ObservableProperty]
        private int _objectsTotalPages = 1;

        // Filter properties for database objects 
        [ObservableProperty]
        private string _selectedObjectType = "All Types";

        [ObservableProperty]
        private ObservableCollection<string> _objectTypes = new()
        {
            "All Types",
            "TABLE",
            "VIEW",
            "MATERIALIZED VIEW",
            "SEQUENCE",
            "PROCEDURE",
            "FUNCTION",
            "PACKAGE"
        };

        [ObservableProperty]
        private bool _showSystemObjects = false;

        [ObservableProperty]
        private ObservableCollection<SystemPrivilegeItem> _systemPrivileges = new();

        public bool IsGeneralTabActive => SelectedTab == "General";
        public bool IsUsersTabActive => SelectedTab == "Users";
        public bool IsPrivilegesTabActive => SelectedTab == "Privileges";
        public bool IsSystemPrivilegesTabActive => SelectedTab == "SystemPrivileges";


        public bool IsColumnPermissionsEnabled
        {
            get
            {
                return Privileges.Any(p => p.IsChecked && p.SupportsColumnLevel) && SelectedDatabaseObject != null;
            }
        }

        public ObservableCollection<string> DisplayPrivileges
        {
            get
            {
                var result = new ObservableCollection<string>();

                if (CurrentRoleInfo == null) return result;

                // Hiển thị System Privileges
                foreach (var sysPriv in CurrentRoleInfo.SystemPrivileges)
                {
                    string displayText = sysPriv.AdminOption == "YES"
                        ? $"SYSTEM: {sysPriv.Privilege} (WITH ADMIN OPTION)"
                        : $"SYSTEM: {sysPriv.Privilege}";
                    result.Add(displayText);
                }

                // Hiển thị Object Privileges
                foreach (var objPriv in CurrentRoleInfo.ObjectPrivileges)
                {
                    string displayText = objPriv.Grantable == "YES"
                        ? $"{objPriv.Privilege} ON {objPriv.Owner}.{objPriv.TableName} (WITH GRANT OPTION)"
                        : $"{objPriv.Privilege} ON {objPriv.Owner}.{objPriv.TableName}";
                    result.Add(displayText);
                }

                return result;
            }
        }

        // Get columns for a specific privilege - each privilege gets its own cloned collection
        public ObservableCollection<ColumnItem> GetColumnsForPrivilege(string privilegeName)
        {
            var result = new ObservableCollection<ColumnItem>();

            foreach (var column in CurrentColumns)
            {
                // Clone column for this privilege with independent IsChecked state
                result.Add(new ColumnItem 
                { 
                    Name = column.Name,
                    IsChecked = false  // Each privilege starts unchecked
                });
            }

            return result;
        }

        public RoleDetailViewModel(IRoleService roleService, IUserService userService, IMetadataService metadataService, IPrivilegeService privilegeService)
        {
            _roleService = roleService;
            _userService = userService;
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
            }
            else
            {
                CurrentColumns.Clear();
                ColumnPrivilegeGroups.Clear();
            }

            // Uncheck all privileges when object changes
            foreach (var privilege in Privileges)
            {
                privilege.IsChecked = false;
            }

            // Clear column privilege groups after unchecking
            UpdateColumnPrivilegeGroups();
        }

        private async Task LoadRoleDetailAsync()
        {
            if (Role == null || _isLoading) return;

            try
            {
                IsBusy = true;
                _isLoading = true;

                await LoadRoleInfoAsync();
                await LoadUsersDataAsync();
                await LoadPrivilegesData();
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

                // Reload data after saving
                await LoadRoleDetailAsync();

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
        // PRIVILEGE GRANT/REVOKE COMMANDS
        // =============================================================================

        [RelayCommand]
        private async Task GrantPrivilegesAsync()
        {
            if (Role == null || SelectedDatabaseObject == null)
            {
                await Shell.Current.DisplayAlertAsync("Error", "Please select a database object first", "OK");
                return;
            }

            var selectedPrivileges = Privileges.Where(p => p.IsChecked).Select(p => p.Name).ToList();

            if (!selectedPrivileges.Any())
            {
                await Shell.Current.DisplayAlertAsync("Info", "Please select at least one privilege to grant", "OK");
                return;
            }

            try
            {
                IsBusy = true;
                int grantCount = 0;

                // Get privileges with grant option
                var privilegesWithGrant = ShowWithGrantOptions 
                    ? GrantOptionPrivileges.Where(p => p.IsChecked).Select(p => p.Name).ToList()
                    : new List<string>();

                // Track which privileges were granted at column level
                var columnLevelGranted = new HashSet<string>();

                // Process all column-level privileges from ColumnPrivilegeGroups
                foreach (var group in ColumnPrivilegeGroups)
                {
                    // Get columns selected for this specific privilege
                    var selectedColumns = group.Columns
                        .Where(c => c.IsChecked)
                        .Select(c => c.Name)
                        .ToList();

                    if (selectedColumns.Any())
                    {
                        foreach (var column in selectedColumns)
                        {
                            await _privilegeService.GrantColumnPrivilegeAsync(
                                Role.Name, 
                                SelectedDatabaseObject.Name, 
                                column, 
                                group.PrivilegeName);
                            grantCount++;
                        }
                        columnLevelGranted.Add(group.PrivilegeName);
                    }
                }

                // Grant object-level privileges (excluding those granted at column level)
                var objectLevelPrivileges = selectedPrivileges.Except(columnLevelGranted).ToList();

                foreach (var privilege in objectLevelPrivileges)
                {
                    bool withGrant = privilegesWithGrant.Contains(privilege);
                    await _privilegeService.GrantObjectPrivilegeAsync(
                        Role.Name, 
                        SelectedDatabaseObject.Name, 
                        privilege, 
                        withGrant);
                    grantCount++;
                }

                // Reload current privileges
                await LoadRoleInfoAsync();

                await Shell.Current.DisplayAlertAsync("Success", $"Granted {grantCount} privilege(s) successfully", "OK");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] Error granting privileges: {ex.Message}");
                await Shell.Current.DisplayAlertAsync("Error", $"Failed to grant privileges: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task RevokePrivilegesAsync()
        {
            if (Role == null || SelectedDatabaseObject == null)
            {
                await Shell.Current.DisplayAlertAsync("Error", "Please select a database object first", "OK");
                return;
            }

            var selectedPrivileges = Privileges.Where(p => p.IsChecked).Select(p => p.Name).ToList();

            if (!selectedPrivileges.Any())
            {
                await Shell.Current.DisplayAlertAsync("Info", "Please select at least one privilege to revoke", "OK");
                return;
            }

            var confirm = await Shell.Current.DisplayAlertAsync(
                "Confirm Revoke",
                $"Are you sure you want to revoke {selectedPrivileges.Count} privilege(s) from {SelectedDatabaseObject.Name}?",
                "Revoke",
                "Cancel");

            if (!confirm) return;

            try
            {
                IsBusy = true;
                int revokeCount = 0;

                // Revoke object-level privileges
                foreach (var privilege in selectedPrivileges)
                {
                    await _privilegeService.RevokeObjectPrivilegeAsync(Role.Name, SelectedDatabaseObject.Name, privilege);
                    revokeCount++;
                }

                // Reload current privileges
                await LoadRoleInfoAsync();

                // Uncheck revoked privileges
                foreach (var privilege in Privileges.Where(p => selectedPrivileges.Contains(p.Name)))
                {
                    privilege.IsChecked = false;
                }

                await Shell.Current.DisplayAlertAsync("Success", $"Revoked {revokeCount} privilege(s) successfully", "OK");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] Error revoking privileges: {ex.Message}");
                await Shell.Current.DisplayAlertAsync("Error", $"Failed to revoke privileges: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task SaveSystemPrivilegesAsync()
        {
            if (Role == null) return;

            try
            {
                IsBusy = true;
                int grantCount = 0;
                int revokeCount = 0;

                // Load current state from DB để so sánh
                var currentRoleInfo = await _roleService.GetRoleInfoAsync(Role.Name);
                var currentGranted = currentRoleInfo.SystemPrivileges.Select(p => p.Privilege).ToHashSet();

                foreach (var privilege in SystemPrivileges)
                {
                    bool wasGranted = currentGranted.Contains(privilege.Name);
                    bool isGranted = privilege.IsGranted;

                    if (isGranted && !wasGranted)
                    {
                        // Grant new privilege
                        await _privilegeService.GrantSystemPrivilegeAsync(Role.Name, privilege.Name, privilege.WithAdmin);
                        grantCount++;
                        System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] Granted system privilege: {privilege.Name}");
                    }
                    else if (!isGranted && wasGranted)
                    {
                        // Revoke privilege
                        await _privilegeService.RevokeSystemPrivilegeAsync(Role.Name, privilege.Name);
                        revokeCount++;
                        System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] Revoked system privilege: {privilege.Name}");
                    }
                    else if (isGranted && wasGranted)
                    {
                        // Check if WITH ADMIN changed
                        var current = currentRoleInfo.SystemPrivileges.First(p => p.Privilege == privilege.Name);
                        bool currentWithAdmin = current.AdminOption == "YES";

                        if (privilege.WithAdmin != currentWithAdmin)
                        {
                            // Need to revoke and re-grant with new option
                            await _privilegeService.RevokeSystemPrivilegeAsync(Role.Name, privilege.Name);
                            await _privilegeService.GrantSystemPrivilegeAsync(Role.Name, privilege.Name, privilege.WithAdmin);
                            grantCount++;
                            System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] Updated WITH ADMIN for: {privilege.Name}");
                        }
                    }
                }

                if (grantCount > 0 || revokeCount > 0)
                {
                    await Shell.Current.DisplayAlertAsync(
                        "Success",
                        $"System privileges updated:\n• Granted: {grantCount}\n• Revoked: {revokeCount}",
                        "OK");

                    // Reload data
                    await LoadRoleInfoAsync();
                }
                else
                {
                    await Shell.Current.DisplayAlertAsync("Info", "No changes to save", "OK");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] Error saving system privileges: {ex.Message}");
                await Shell.Current.DisplayAlertAsync("Error", $"Failed to save system privileges: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        // =============================================================================
        // DATA LOADING
        // =============================================================================

        private async Task LoadRoleInfoAsync()
        {
            if (Role == null) return;

            try
            {
                System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] LoadRoleInfoAsync called for role: {Role.Name}");
                
                CurrentRoleInfo = await _roleService.GetRoleInfoAsync(Role.Name);
                
                OnPropertyChanged(nameof(DisplayPrivileges));

                await LoadSystemPrivilegesAsync();

                System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] Role info loaded: SysPrivs={CurrentRoleInfo.SysPrivCount}, ObjPrivs={CurrentRoleInfo.ObjPrivCount}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] Failed to load role info: {ex.Message}");
                await Shell.Current.DisplayAlertAsync("Error", $"Failed to load role info: {ex.Message}", "OK");
            }
        }

        private async Task LoadUsersDataAsync()
        {
            if (Role == null) return;

            try
            {
                // Load ALL users
                var (allUsers, _) = await _userService.GetUsersAsync(
                    search: null,
                    roleName: null,
                    page: 1,
                    pageSize: 1000
                );

                // Load users WITH this role
                var (assignedUsers, _) = await _userService.GetUsersAsync(
                    search: null,
                    roleName: Role.Name,
                    page: 1,
                    pageSize: 1000
                );

                // Calculate available users (all - assigned)
                var assignedUsernames = assignedUsers.Select(u => u.Username).ToHashSet();
                var availableUsernames = allUsers
                    .Where(u => !assignedUsernames.Contains(u.Username))
                    .Select(u => u.Username)
                    .ToList();

                AvailableUsers.Clear();
                foreach (var username in availableUsernames)
                {
                    AvailableUsers.Add(username);
                }

                AssignedUsers.Clear();
                foreach (var user in assignedUsers)
                {
                    AssignedUsers.Add(user.Username);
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
                // Determine object type filter (null if "All Types" selected)
                string? typeFilter = SelectedObjectType == "All Types" ? null : SelectedObjectType;
                
                // Determine scope ("USER" or "ALL")
                string scope = ShowSystemObjects ? "ALL" : "USER";
                
                // Load database objects with pagination and filters
                var (objects, pagination) = await _metadataService.GetAllDatabaseObjectsAsync(
                    ObjectSearchText,
                    typeFilter,
                    scope,
                    ObjectsCurrentPage,
                    50
                );

                DatabaseObjects.Clear();
                foreach (var obj in objects)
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

                // UPDATE PAGINATION PROPERTIES ← THIS IS THE FIX!
                ObjectsTotalPages = pagination.TotalPages;
                
                System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] Updated pagination: Page {ObjectsCurrentPage}/{ObjectsTotalPages} (Type: {typeFilter ?? "All"}, Scope: {scope})");

                Privileges = new ObservableCollection<PrivilegeItem>
                {
                    new PrivilegeItem { Name = "SELECT", IsChecked = false, SupportsColumnLevel = true },
                    new PrivilegeItem { Name = "INSERT", IsChecked = false, SupportsColumnLevel = true },
                    new PrivilegeItem { Name = "UPDATE", IsChecked = false, SupportsColumnLevel = true },
                    new PrivilegeItem { Name = "DELETE", IsChecked = false, SupportsColumnLevel = false },
                    new PrivilegeItem { Name = "EXECUTE", IsChecked = false, SupportsColumnLevel = false },
                    new PrivilegeItem { Name = "ALTER", IsChecked = false, SupportsColumnLevel = false },
                    new PrivilegeItem { Name = "INDEX", IsChecked = false, SupportsColumnLevel = false },
                    new PrivilegeItem { Name = "REFERENCES", IsChecked = false, SupportsColumnLevel = true }
                };

                // Subscribe to privilege changes for IsColumnPermissionsEnabled
                foreach (var privilege in Privileges)
                {
                    privilege.PropertyChanged += (s, e) =>
                    {
                        if (e.PropertyName == nameof(PrivilegeItem.IsChecked))
                        {
                            OnPropertyChanged(nameof(IsColumnPermissionsEnabled));

                            UpdateHasAnyPrivilegesSelected();
                            UpdateColumnPrivilegeGroups();

                            if (ShowWithGrantOptions)
                            {
                                UpdateGrantOptionPrivileges();
                            }
                        }
                    };
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", $"Failed to load privileges data: {ex.Message}", "OK");
            }
        }

        private async Task LoadSystemPrivilegesAsync()
        {
            try
            {
                // Danh sách system privileges phổ biến trong Oracle
                var privilegeList = new List<(string Name, string Description)>
        {
            ("CREATE SESSION", "Allows user to connect to the database"),
            ("CREATE TABLE", "Allows user to create tables in their schema"),
            ("CREATE VIEW", "Allows user to create views in their schema"),
            ("CREATE PROCEDURE", "Allows user to create stored procedures"),
            ("CREATE SEQUENCE", "Allows user to create sequences"),
            ("CREATE TRIGGER", "Allows user to create triggers"),
            ("CREATE TYPE", "Allows user to create object types"),
            ("CREATE SYNONYM", "Allows user to create synonyms"),
            ("CREATE USER", "Allows user to create new database users"),
            ("ALTER USER", "Allows user to modify user accounts"),
            ("DROP USER", "Allows user to drop user accounts"),
            ("CREATE ROLE", "Allows user to create new roles"),
            ("DROP ANY ROLE", "Allows user to drop any role"),
            ("GRANT ANY ROLE", "Allows user to grant any role to others"),
            ("CREATE ANY TABLE", "Allows user to create tables in any schema"),
            ("DROP ANY TABLE", "Allows user to drop tables in any schema"),
            ("SELECT ANY TABLE", "Allows user to query any table"),
            ("INSERT ANY TABLE", "Allows user to insert into any table"),
            ("UPDATE ANY TABLE", "Allows user to update any table"),
            ("DELETE ANY TABLE", "Allows user to delete from any table")
        };

                SystemPrivileges.Clear();

                // Check which privileges are currently granted from RoleInfo
                var grantedPrivileges = CurrentRoleInfo?.SystemPrivileges ?? new List<SystemPrivilege>();

                foreach (var (name, description) in privilegeList)
                {
                    var granted = grantedPrivileges.FirstOrDefault(p => p.Privilege == name);

                    var item = new SystemPrivilegeItem
                    {
                        Name = name,
                        Description = description,
                        IsGranted = granted != null,
                        WithAdmin = granted?.AdminOption == "YES"
                    };

                    SystemPrivileges.Add(item);
                }

                System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] Loaded {SystemPrivileges.Count} system privileges");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] Failed to load system privileges: {ex.Message}");
                await Shell.Current.DisplayAlertAsync("Error", $"Failed to load system privileges: {ex.Message}", "OK");
            }
        }

        private void UpdateHasAnyPrivilegesSelected()
        {
            HasAnyPrivilegesSelected = Privileges?.Any(p => p.IsChecked) ?? false;
        }

        private void UpdateColumnPrivilegeGroups()
        {
            ColumnPrivilegeGroups.Clear();

            if (Privileges == null || SelectedDatabaseObject == null) return;

            // Only add privileges that are BOTH checked AND support column level
            var enabledPrivileges = Privileges
                .Where(p => p.IsChecked && p.SupportsColumnLevel)
                .Select(p => p.Name)
                .ToList();

            foreach (var privName in enabledPrivileges)
            {
                var group = new ColumnPrivilegeGroup
                {
                    PrivilegeName = privName,
                    Columns = GetColumnsForPrivilege(privName)
                };
                ColumnPrivilegeGroups.Add(group);
            }

            System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] Enabled column privilege groups: {string.Join(", ", enabledPrivileges)}");
        }

        private void UpdateGrantOptionPrivileges()
        {
            GrantOptionPrivileges.Clear();

            if (Privileges == null) return;

            foreach (var priv in Privileges.Where(p => p.IsChecked))
            {
                GrantOptionPrivileges.Add(new PrivilegeItem
                {
                    Name = priv.Name,
                    IsChecked = false
                });
            }
        }

        partial void OnShowWithGrantOptionsChanged(bool value)
        {
            if (value)
            {
                UpdateGrantOptionPrivileges();
            }
        }

        private async Task LoadTableColumnsAsync(string tableName)
        {
            try
            {
                IsBusy = true;

                var columns = await _metadataService.GetTableColumnsAsync(tableName);

                CurrentColumns.Clear();

                // Load columns - simple and straightforward
                foreach (var column in columns)
                {
                    CurrentColumns.Add(new ColumnItem { Name = column.Name });
                }

                System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] Loaded {CurrentColumns.Count} columns");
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
        // PAGINATION COMMANDS FOR DATABASE OBJECTS
        // =============================================================================
        
        [RelayCommand]
        private async Task SearchObjectsAsync()
        {
            System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] SearchObjects called with: '{ObjectSearchText}'");
            ObjectsCurrentPage = 1; // Reset to page 1 when searching
            await LoadPrivilegesData();
        }

        [RelayCommand]
        private async Task NextObjectsPageAsync()
        {
            if (ObjectsCurrentPage < ObjectsTotalPages)
            {
                System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] NextPage: {ObjectsCurrentPage} → {ObjectsCurrentPage + 1}");
                ObjectsCurrentPage++;
                await LoadPrivilegesData();
            }
        }

        [RelayCommand]
        private async Task PreviousObjectsPageAsync()
        {
            if (ObjectsCurrentPage > 1)
            {
                System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] PreviousPage: {ObjectsCurrentPage} → {ObjectsCurrentPage - 1}");
                ObjectsCurrentPage--;
                await LoadPrivilegesData();
            }
        }

        // Property changed handlers for filters
        partial void OnSelectedObjectTypeChanged(string value)
        {
            System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] Object type filter changed to: {value}");
            ObjectsCurrentPage = 1; // Reset to page 1
            _ = LoadPrivilegesData();
        }

        partial void OnShowSystemObjectsChanged(bool value)
        {
            System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] Show system objects changed to: {value}");
            ObjectsCurrentPage = 1; // Reset to page 1
            _ = LoadPrivilegesData();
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

            // Load current assigned users from DB
            var (assignedUsersFromDb, _) = await _userService.GetUsersAsync(
                search: null,
                roleName: Role.Name,
                page: 1,
                pageSize: 1000
            );
            var assignedUsernamesFromDb = assignedUsersFromDb.Select(u => u.Username).ToList();

            var usersToGrant = AssignedUsers.Except(assignedUsernamesFromDb).ToList();
            var usersToRevoke = assignedUsernamesFromDb.Except(AssignedUsers).ToList();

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
    }
}
