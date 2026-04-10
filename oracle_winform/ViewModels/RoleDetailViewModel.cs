using CommunityToolkit.Mvvm.ComponentModel;
using oracle_winform.Models;
using oracle_winform.Models.Enums;
using oracle_winform.Types;
using oracle_winform.Services;
using System.Collections.ObjectModel;

namespace oracle_winform.ViewModels
{
    public partial class RoleDetailViewModel : BaseViewModel
    {
        private readonly IRoleService _roleService;
        private readonly IUserService _userService;
        private readonly IMetadataService _metadataService;
        private readonly IPrivilegeService _privilegeService;
        private bool _isLoading = false;

        public event EventHandler<string>? ErrorOccurred;
        public event EventHandler<string>? SuccessNotification;
        public event EventHandler<string>? ValidationError;

        [ObservableProperty]
        private Role? _role;

        [ObservableProperty]
        private RoleInfo? _currentRoleInfo;

        [ObservableProperty]
        private string _password = string.Empty;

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
        private ObservableCollection<ColumnItem> _currentColumns = new();

        [ObservableProperty]
        private ObservableCollection<ColumnPrivilegeGroup> _columnPrivilegeGroups = new();

        [ObservableProperty]
        private DatabaseObject? _selectedDatabaseObject;

        [ObservableProperty]
        private bool _hasAnyPrivilegesSelected;

        [ObservableProperty]
        private bool _showWithGrantOptions;

        [ObservableProperty]
        private ObservableCollection<PrivilegeItem> _grantOptionPrivileges = new();

        [ObservableProperty]
        private string _objectSearchText = string.Empty;

        [ObservableProperty]
        private int _objectsCurrentPage = 1;

        [ObservableProperty]
        private int _objectsTotalPages = 1;

        [ObservableProperty]
        private string _selectedObjectType = "All Types";

        [ObservableProperty]
        private ObservableCollection<string> _objectTypes = new()
        {
            "All Types", "TABLE", "VIEW", "MATERIALIZED VIEW",
            "SEQUENCE", "PROCEDURE", "FUNCTION", "PACKAGE"
        };

        [ObservableProperty]
        private bool _showSystemObjects = false;

        [ObservableProperty]
        private ObservableCollection<SystemPrivilegeItem> _systemPrivileges = new();

        [ObservableProperty]
        private int _systemPrivilegesCurrentPage = 1;

        [ObservableProperty]
        private int _systemPrivilegesTotalPages = 1;

        [ObservableProperty]
        private int _systemPrivilegesPageSize = 20;

        [ObservableProperty]
        private List<string> _displayObjectCurrentPrivilege = new();

        [ObservableProperty]
        private List<string> _displaySelectedObjectPrivileges = new();

        [ObservableProperty]
        private List<string> _displaySystemCurrentPrivilege = new();

        public bool IsColumnPermissionsEnabled =>
            Privileges.Any(p => p.IsChecked && p.SupportsColumnLevel) && SelectedDatabaseObject != null;

        public RoleDetailViewModel(IRoleService roleService, IUserService userService,
            IMetadataService metadataService, IPrivilegeService privilegeService)
        {
            _roleService = roleService;
            _userService = userService;
            _metadataService = metadataService;
            _privilegeService = privilegeService;
            Title = "Role Details";
        }

        partial void OnRoleChanged(Role? value)
        {
            if (value != null)
            {
                SystemPrivilegesCurrentPage = 1;
                Title = $"Role: {value.Name}";
                HasPassword = value.HasPassword;
            }
        }

        partial void OnSelectedDatabaseObjectChanged(DatabaseObject? value)
        {
            System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] SelectedDatabaseObject changed to: {value?.Owner}.{value?.Name ?? "null"}");

            OnPropertyChanged(nameof(IsColumnPermissionsEnabled));

            if (value != null)
            {
                // Update Privileges based on object type
                var applicablePrivileges = GetPrivilegesForObjectType(value.Type);
                Privileges.Clear();
                foreach (var priv in applicablePrivileges)
                {
                    Privileges.Add(priv);
                }

                System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] Loaded {Privileges.Count} privileges for {value.Type}");

                // Pass the fully qualified name (OWNER.TABLE_NAME)
                string qualifiedName = string.IsNullOrEmpty(value.Owner)
                    ? value.Name
                    : $"{value.Owner}.{value.Name}";

                System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] Loading columns for: {qualifiedName}");
                _ = LoadTableColumnsAsync(qualifiedName);

                LoadCurrentObjectPrivilegesFromCache(value);
            }
            else
            {
                Privileges.Clear();
                CurrentColumns.Clear();
                ColumnPrivilegeGroups.Clear();
                DisplayObjectCurrentPrivilege.Clear();
                OnPropertyChanged(nameof(DisplayObjectCurrentPrivilege));
            }

            foreach (var privilege in Privileges)
            {
                privilege.IsChecked = false;
            }

            UpdateColumnPrivilegeGroups();
        }


        partial void OnSelectedObjectTypeChanged(string value)
        {
            ObjectsCurrentPage = 1;
        }

        partial void OnShowSystemObjectsChanged(bool value)
        {
            ObjectsCurrentPage = 1;
        }

        partial void OnShowWithGrantOptionsChanged(bool value)
        {
            if (value) UpdateGrantOptionPrivileges();
        }

        public async Task LoadRoleDetailAsync()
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
                ErrorOccurred?.Invoke(this, $"Failed to load role details: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
                _isLoading = false;
            }
        }

        public async Task LoadUsersDataAsync()
        {
            if (Role == null) return;

            try
            {
                var (allUsers, _) = await _userService.GetUsersAsync(null, null, 1, 1000);
                var (assignedUsers, _) = await _userService.GetUsersAsync(null, Role.Name, 1, 1000);

                var assignedUsernames = assignedUsers.Select(u => u.Username).ToHashSet();
                var availableUsernames = allUsers.Where(u => !assignedUsernames.Contains(u.Username))
                    .Select(u => u.Username).ToList();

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
                ErrorOccurred?.Invoke(this, $"Failed to load users: {ex.Message}");
            }
        }

        public async Task LoadPrivilegesData()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] LoadPrivilegesData - Page {ObjectsCurrentPage}, Type: {SelectedObjectType}, System: {ShowSystemObjects}");

                string? typeFilter = SelectedObjectType == "All Types" ? null : SelectedObjectType;
                string scope = ShowSystemObjects ? "ALL" : "USER";

                var (objects, pagination) = await _metadataService.GetAllDatabaseObjectsAsync(
                    ObjectSearchText, typeFilter, scope, ObjectsCurrentPage, 50);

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

                ObjectsTotalPages = pagination.TotalPages;

                System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] Loaded {objects.Count} objects, Page {ObjectsCurrentPage}/{ObjectsTotalPages}");
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Failed to load privileges: {ex.Message}");
            }
        }
        public async Task SaveAllChangesAsync()
        {
            if (Role == null) return;

            try
            {
                IsBusy = true;

                await HandlePasswordChangesAsync();
                await SaveUserAssignmentsAsync();
                await LoadRoleDetailAsync();

                SuccessNotification?.Invoke(this, "Changes saved successfully");
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Failed to save changes: {ex.Message}");
                throw;
            }
            finally
            {
                IsBusy = false;
            }
        }
        public async Task DropRoleAsync()
        {
            if (Role == null) return;

            try
            {
                IsBusy = true;
                await _roleService.DeleteRoleAsync(Role.Name);
            }
            finally
            {
                IsBusy = false;
            }
        }

        public async Task GrantPrivilegesAsync(DatabaseObject dbObject, List<PrivilegeItem> privileges, List<string> grantOptionPrivileges)
        {
            if (Role == null) return;

            try
            {
                IsBusy = true;
                int grantCount = 0;

                // Tên object đầy đủ: OWNER.NAME (nếu có owner)
                string objectName = string.IsNullOrEmpty(dbObject.Owner)
                    ? dbObject.Name
                    : $"{dbObject.Owner}.{dbObject.Name}";

                foreach (var privilege in privileges)
                {
                    // Privilege nào được chọn WITH GRANT OPTION?
                    bool withGrant = grantOptionPrivileges.Contains(privilege.Name, StringComparer.OrdinalIgnoreCase);

                    var columns = privilege.GrantedColumns ?? new List<string>();
                    bool hasColumns = columns.Count > 0 && privilege.SupportsColumnLevel;

                    if (!hasColumns)
                    {
                        // Không chọn cột → grant object-level
                        await _privilegeService.GrantObjectPrivilegeAsync(
                            Role.Name,
                            objectName,
                            privilege.Name,
                            withGrant);

                        grantCount++;
                    }
                    else
                    {
                        // Ghép các cột thành chuỗi phân cách bằng dấu phẩy
                        string columnsPart = string.Join(", ", columns);
                        await _privilegeService.GrantColumnPrivilegeAsync(
                                Role.Name,
                                objectName,
                                columnsPart,
                                privilege.Name,
                                withGrant);
                        grantCount++;
                    }
                }

                await LoadRoleInfoAsync();
                SuccessNotification?.Invoke(this, $"Granted {grantCount} privilege(s)");
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Failed to grant privileges: {ex.Message}");
                throw;
            }
            finally
            {
                IsBusy = false;
            }
        }

        public async Task RevokePrivilegesAsync(DatabaseObject dbObject, List<PrivilegeItem> privileges)
        {
            if (Role == null) return;

            try
            {
                IsBusy = true;
                int revokeCount = 0;

                foreach (var privilege in privileges)
                {
                    await _privilegeService.RevokeObjectPrivilegeAsync(Role.Name, dbObject.Name, privilege.Name);
                    revokeCount++;
                }

                await LoadRoleInfoAsync();

                foreach (var privilege in Privileges.Where(p => privileges.Any(pr => pr.Name == p.Name)))
                {
                    privilege.IsChecked = false;
                }

                SuccessNotification?.Invoke(this, $"Revoked {revokeCount} privilege(s)");
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Failed to revoke privileges: {ex.Message}");
                throw;
            }
            finally
            {
                IsBusy = false;
            }
        }

        public async Task GrantSystemPrivilegesAsync(List<SystemPrivilegeItem> privileges, List<string> withAdminOption)
        {
            if (Role == null || privileges.Count == 0) return;

            try
            {
                IsBusy = true;
                int grantCount = 0;

                foreach (var privilege in privileges)
                {
                    // Chỉ grant những privilege chưa được granted hoặc cần update admin option
                    bool withGrant = withAdminOption.Contains(privilege.Name, StringComparer.OrdinalIgnoreCase);

                    await _privilegeService.GrantSystemPrivilegeAsync(Role.Name, privilege.Name, withGrant);
                    grantCount++;
                }

                // Reload data
                await LoadRoleInfoAsync();

                if (grantCount > 0)
                {
                    SuccessNotification?.Invoke(this, $"Granted {grantCount} system privilege(s) successfully");
                }
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Failed to grant system privileges: {ex.Message}");
                throw;
            }
            finally
            {
                IsBusy = false;
            }
        }

        public async Task RevokeSystemPrivilegesAsync(List<SystemPrivilegeItem> privileges)
        {
            if (Role == null || privileges.Count == 0) return;

            try
            {
                IsBusy = true;
                int revokeCount = 0;

                foreach (var privilege in privileges)
                {
                    // Chỉ revoke những privilege đang được granted
                    var existing = SystemPrivileges.FirstOrDefault(p => p.Name == privilege.Name && p.IsGranted);

                    if (existing != null)
                    {
                        await _privilegeService.RevokeSystemPrivilegeAsync(Role.Name, privilege.Name);
                        revokeCount++;

                        System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] Revoked {privilege.Name} from {Role.Name}");
                    }
                }

                // Reload data
                await LoadRoleInfoAsync();

                if (revokeCount > 0)
                {
                    SuccessNotification?.Invoke(this, $"Revoked {revokeCount} system privilege(s) successfully");
                }
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Failed to revoke system privileges: {ex.Message}");
                throw;
            }
            finally
            {
                IsBusy = false;
            }
        }

        public async Task SaveUserAssignmentsAsync()
        {
            if (Role == null) return;

            var (assignedUsersFromDb, _) = await _userService.GetUsersAsync(null, Role.Name, 1, 1000);
            var assignedUsernamesFromDb = assignedUsersFromDb.Select(u => u.Username).ToList();

            var usersToGrant = AssignedUsers.Except(assignedUsernamesFromDb).ToList();
            var usersToRevoke = assignedUsernamesFromDb.Except(AssignedUsers).ToList();

            foreach (var username in usersToGrant)
            {
                await _privilegeService.GrantRoleToUserAsync(username, Role.Name, false);
            }

            foreach (var username in usersToRevoke)
            {
                await _privilegeService.RevokeRoleFromUserAsync(username, Role.Name);
            }
        }

        private async Task LoadRoleInfoAsync()
        {
            if (Role == null) return;

            try
            {
                CurrentRoleInfo = await _roleService.GetRoleInfoAsync(Role.Name);
                await LoadSystemPrivilegesAsync();
                LoadAllCurrentObjectPrivilegesAsync();
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Failed to load role info: {ex.Message}");
            }
        }

        private async Task LoadSystemPrivilegesAsync()
        {
            try
            {
                var (allPrivilegeNames, pagination) = await _privilegeService.GetAllSystemPrivilegesAsync(
                    page: SystemPrivilegesCurrentPage,
                    pageSize: SystemPrivilegesPageSize);

                SystemPrivilegesTotalPages = pagination.TotalPages;

                SystemPrivileges.Clear();
                var grantedPrivileges = CurrentRoleInfo?.SystemPrivileges ?? new List<SystemPrivilege>();

                foreach (var name in allPrivilegeNames)
                {
                    var granted = grantedPrivileges.FirstOrDefault(p => p.Privilege == name);
                    SystemPrivileges.Add(new SystemPrivilegeItem
                    {
                        Name = name,
                        Description = string.Empty,
                        IsGranted = granted != null,
                        WithAdmin = granted?.AdminOption == "YES"
                    });
                }
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Failed to load system privileges: {ex.Message}");
            }
        }

        public async void LoadAllCurrentObjectPrivilegesAsync()
        {
            if (CurrentRoleInfo == null) return;

            try
            {
                DisplayObjectCurrentPrivilege.Clear();

                // Load ALL object privileges for this role (not filtered by selected object)
                foreach (var priv in CurrentRoleInfo.ObjectPrivileges)
                {
                    string display = $"{priv.Owner}.{priv.TableName}: {priv.Privilege}";
                    
                    if (!string.IsNullOrEmpty(priv.ColumnName) && priv.ColumnName != "All columns")
                    {
                        display += $" ({priv.ColumnName})";
                    }

                    if (priv.Grantable == "YES")
                    {
                        display += " [WITH GRANT]";
                    }

                    DisplayObjectCurrentPrivilege.Add(display);
                }

                OnPropertyChanged(nameof(DisplayObjectCurrentPrivilege));

                System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] Loaded {DisplayObjectCurrentPrivilege.Count} all current object privileges for {Role.Name}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] Error loading all current object privileges: {ex.Message}");
                DisplayObjectCurrentPrivilege.Clear();
            }
        }

        public async Task NextSystemPrivilegesPageAsync()
        {
            if (SystemPrivilegesCurrentPage < SystemPrivilegesTotalPages)
            {
                SystemPrivilegesCurrentPage++;
                await LoadSystemPrivilegesAsync();
            }
        }

        public async Task PreviousSystemPrivilegesPageAsync()
        {
            if (SystemPrivilegesCurrentPage > 1)
            {
                SystemPrivilegesCurrentPage--;
                await LoadSystemPrivilegesAsync();
            }
        }

        private void UpdateColumnPrivilegeGroups()
        {
            ColumnPrivilegeGroups.Clear();
            if (Privileges == null || SelectedDatabaseObject == null) return;

            var enabledPrivileges = Privileges.Where(p => p.IsChecked && p.SupportsColumnLevel).ToList();

            foreach (var priv in enabledPrivileges)
            {
                ColumnPrivilegeGroups.Add(new ColumnPrivilegeGroup
                {
                    PrivilegeName = priv.Name,
                    Columns = GetColumnsForPrivilege(priv.Name)
                });
            }
        }

        public ObservableCollection<ColumnItem> GetColumnsForPrivilege(string privilegeName)
        {
            var result = new ObservableCollection<ColumnItem>();
            foreach (var column in CurrentColumns)
            {
                result.Add(new ColumnItem { Name = column.Name, IsChecked = false });
            }
            return result;
        }

        private void UpdateGrantOptionPrivileges()
        {
            GrantOptionPrivileges.Clear();
            foreach (var priv in Privileges.Where(p => p.IsChecked))
            {
                GrantOptionPrivileges.Add(new PrivilegeItem { Name = priv.Name });
            }
        }

        private async Task LoadTableColumnsAsync(string tableName)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] Loading columns for: {tableName}");

                IsBusy = true;
                var columns = await _metadataService.GetTableColumnsAsync(tableName);

                CurrentColumns.Clear();
                foreach (var column in columns)
                {
                    CurrentColumns.Add(new ColumnItem { Name = column.Name });
                }

                System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] Loaded {CurrentColumns.Count} columns");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] Error loading columns: {ex.Message}");
                ErrorOccurred?.Invoke(this, $"Failed to load columns: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task<bool> HandlePasswordChangesAsync()
        {
            if (Role == null) return false;

            try
            {
                if (HasPassword && !string.IsNullOrWhiteSpace(Password))
                {
                    if (!ValidatePassword(Password, out string validationError))
                    {
                        ValidationError?.Invoke(this, validationError);
                        return false;
                    }

                    await _roleService.UpdateRolePasswordAsync(Role.Name, Password);
                    Password = string.Empty;
                    Role.HasPassword = true;
                    return true;
                }
                else if (!HasPassword && Role.HasPassword)
                {
                    await _roleService.UpdateRolePasswordAsync(Role.Name, null);
                    Role.HasPassword = false;
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to update password: {ex.Message}", ex);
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
                errorMessage = "Password must be at least 6 characters";
                return false;
            }

            return true;
        }

        private List<PrivilegeItem> GetPrivilegesForObjectType(DatabaseObjectType objectType)
        {
            return objectType switch
            {
                DatabaseObjectType.Table or DatabaseObjectType.View or DatabaseObjectType.MaterializedView => new()
                {
                    new() { Name = "SELECT" },
                    new() { Name = "INSERT", SupportsColumnLevel = true },
                    new() { Name = "UPDATE", SupportsColumnLevel = true },
                    new() { Name = "DELETE" },
                    new() { Name = "ALTER" },
                    new() { Name = "INDEX" },
                    new() { Name = "REFERENCES", SupportsColumnLevel = true }
                },
                DatabaseObjectType.Sequence => new()
                {
                    new() { Name = "SELECT" },
                    new() { Name = "ALTER" }
                },
                DatabaseObjectType.Function or DatabaseObjectType.Procedure or DatabaseObjectType.Package => new()
                {
                    new() { Name = "EXECUTE" }
                },
                _ => new()
            };
        }

        public void LoadCurrentObjectPrivilegesFromCache(DatabaseObject dbObject)
        {
            if (CurrentRoleInfo == null || dbObject == null)
            {
                DisplaySelectedObjectPrivileges.Clear();
                return;
            }

            try
            {
                // Filter object privileges từ CurrentRoleInfo
                var currentPrivileges = CurrentRoleInfo.ObjectPrivileges
                    .Where(p => p.Owner.Equals(dbObject.Owner, StringComparison.OrdinalIgnoreCase) &&
                               p.TableName.Equals(dbObject.Name, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                DisplaySelectedObjectPrivileges.Clear();

                foreach (var priv in currentPrivileges)
                {
                    string privDisplay = priv.Privilege;
                    
                    privDisplay += string.IsNullOrEmpty(priv.ColumnName)
                        ? ""
                        : $" ({priv.ColumnName})";

                    if (priv.Grantable == "YES")
                    {
                        privDisplay += " (WITH GRANT OPTION)";
                    }
                    DisplaySelectedObjectPrivileges.Add(privDisplay);
                }

                // Trigger property changed to update privilege panel only
                OnPropertyChanged(nameof(DisplaySelectedObjectPrivileges));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] Error loading current privileges: {ex.Message}");
                DisplaySelectedObjectPrivileges.Clear();
            }
        }

        public void LoadCurrentSystemPrivilegesFromCache()
        {
            if (CurrentRoleInfo == null)
            {
                DisplaySystemCurrentPrivilege.Clear();
                return;
            }
            try
            {
                // Lấy danh sách system privileges đã granted
                var grantedPrivileges = CurrentRoleInfo.SystemPrivileges;

                DisplaySystemCurrentPrivilege.Clear();
                foreach (var priv in grantedPrivileges)
                {
                    string privDisplay = priv.Privilege;
                    if (priv.AdminOption == "YES")
                    {
                        privDisplay += " (WITH ADMIN OPTION)";
                    }

                    DisplaySystemCurrentPrivilege.Add(privDisplay);
                }
                // Trigger property changed để UI update
                OnPropertyChanged(nameof(DisplaySystemCurrentPrivilege));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[RoleDetailViewModel] Error loading current system privileges: {ex.Message}");
                DisplaySystemCurrentPrivilege.Clear();
            }
        }
    }
}

