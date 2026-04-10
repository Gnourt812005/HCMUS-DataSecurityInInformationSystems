using CommunityToolkit.Mvvm.ComponentModel;
using oracle_winform.Models;
using oracle_winform.Models.Enums;
using oracle_winform.Types;
using oracle_winform.Services;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace oracle_winform.ViewModels
{
    public partial class UserDetailViewModel : BaseViewModel
    {
        private readonly IUserService _userService;
        private readonly IMetadataService _metadataService;
        private readonly IPrivilegeService _privilegeService;

        // hàm OnErrorOccurred bên form sẽ đăng ký vào đây dùng để hiện error messagebox(Observer Pattern)
        public event EventHandler<string>? ErrorOccurred;
        public event EventHandler<string>? SuccessNotification;


        [ObservableProperty]
        private User? _user;

        [ObservableProperty]
        private string _username = string.Empty;

        [ObservableProperty]
        private string _password = string.Empty;

        [ObservableProperty]
        private string _confirmPassword = string.Empty;

        [ObservableProperty]
        private string _defaultTablespace = string.Empty;

        [ObservableProperty]
        private string _tempTablespace = string.Empty;

        [ObservableProperty]
        private DateTime _createdAt = DateTime.MinValue;

        // ============================================================================
        // OBJECT PRIVILEGES PROPERTIES
        // ============================================================================

        [ObservableProperty]
        private ObservableCollection<DatabaseObject> _databaseObjects = new();

        [ObservableProperty]
        private ObservableCollection<PrivilegeItem> _privileges = new();

        [ObservableProperty]
        private ObservableCollection<ColumnItem> _currentColumns = new();

        [ObservableProperty]
        private DatabaseObject? _selectedDatabaseObject;

        [ObservableProperty]
        private string _objectSearchText = string.Empty;

        [ObservableProperty]
        private int _objectsCurrentPage = 1;

        [ObservableProperty]
        private int _objectsTotalPages = 1;

        [ObservableProperty]
        private string _selectedObjectType = "All Types";

        [ObservableProperty]
        private bool _showSystemObjects = false;

        [ObservableProperty]
        private List<string> _displayObjectCurrentPrivilege = new();

        [ObservableProperty]
        private List<string> _displayAllObjectCurrentPrivileges = new();

        // ============================================================================
        // SYSTEM PRIVILEGES PROPERTIES
        // ============================================================================

        [ObservableProperty]
        private ObservableCollection<SystemPrivilegeItem> _systemPrivileges = new();

        [ObservableProperty]
        private int _sysPrivCurrentPage = 1;

        [ObservableProperty]
        private int _sysPrivTotalPages = 1;

        [ObservableProperty]
        private int _sysPrivPageSize = 20;

        [ObservableProperty]
        private List<string> _displaySystemCurrentPrivilege = new();

        // ============================================================================

        public bool IsColumnPermissionsEnabled =>
            Privileges.Any(p => p.IsChecked && p.SupportsColumnLevel) && SelectedDatabaseObject != null;

        // ============================================================================

        // Computed property for display
        public string CreatedFormatted => CreatedAt.ToString("yyyy-MM-dd HH:mm:ss");

        public string FormTitle => $"User Details - {Username}";

        public UserDetailViewModel(IUserService userService, IMetadataService metadataService, IPrivilegeService privilegeService)
        {
            _userService = userService;
            _metadataService = metadataService;
            _privilegeService = privilegeService;
            Title = "User Details";
        }

        partial void OnUserChanged(User? value)
        {
            if (value != null)
            {
                SysPrivCurrentPage = 1;
                LoadUserData();
                Title = $"User: {value.Username}";
            }
        }

        partial void OnUsernameChanged(string value)
        {
            OnPropertyChanged(nameof(FormTitle));
        }

        partial void OnCreatedAtChanged(DateTime value)
        {
            OnPropertyChanged(nameof(CreatedFormatted));
        }

        private void LoadUserData()
        {
            if (User == null) return;

            Username = User.Username;
            DefaultTablespace = User.DefaultTablespace ?? string.Empty;
            TempTablespace = User.TemporaryTablespace ?? string.Empty;
            CreatedAt = User.CreatedAt;

            // KHÔNG load Password và ConfirmPassword (để trống để user nhập mới)
            Password = string.Empty;
            ConfirmPassword = string.Empty;

            System.Diagnostics.Debug.WriteLine($"[UserDetailViewModel] Loaded data for user: {Username}");
            System.Diagnostics.Debug.WriteLine($"[UserDetailViewModel]   DefaultTablespace: {DefaultTablespace}");
            System.Diagnostics.Debug.WriteLine($"[UserDetailViewModel]   TemporaryTablespace: {TempTablespace}");

            // Load current system privileges
            _ = LoadCurrentSystemPrivilegesFromDatabaseAsync();
            _ = LoadAllCurrentObjectPrivilegesAsync();
        }

        public async Task SaveChangesAsync()
        {
            if (User == null)
                throw new InvalidOperationException("No user loaded");

            try
            {
                IsBusy = true;

                // Prepare parameters for update
                string? passwordToUpdate = null;
                string? defaultTablespaceToUpdate = null;
                string? tempTablespaceToUpdate = null;
                bool hasChanges = false;

                // 1. Check password change
                if (!string.IsNullOrWhiteSpace(Password))
                {
                    if (Password.Length < 6)
                        throw new InvalidOperationException("Password must be at least 6 characters");

                    if (Password != ConfirmPassword)
                        throw new InvalidOperationException("Passwords do not match");

                    passwordToUpdate = Password;
                    hasChanges = true;
                }

                // 2. Check tablespace changes
                bool defaultChanged = !string.IsNullOrEmpty(DefaultTablespace) && 
                                     DefaultTablespace != User.DefaultTablespace;
                bool tempChanged = !string.IsNullOrEmpty(TempTablespace) && 
                                  TempTablespace != User.TemporaryTablespace;

                if (defaultChanged)
                {
                    defaultTablespaceToUpdate = DefaultTablespace;
                    hasChanges = true;
                }

                if (tempChanged)
                {
                    tempTablespaceToUpdate = TempTablespace;
                    hasChanges = true;
                }

                // 3. Execute update if there are changes
                if (hasChanges)
                {
                    System.Diagnostics.Debug.WriteLine($"[UserDetailViewModel] Updating user {User.Username}");
                    if (passwordToUpdate != null)
                        System.Diagnostics.Debug.WriteLine("  - Password: ***");
                    if (defaultTablespaceToUpdate != null)
                        System.Diagnostics.Debug.WriteLine($"  - DefaultTablespace: {User.DefaultTablespace} → {defaultTablespaceToUpdate}");
                    if (tempTablespaceToUpdate != null)
                        System.Diagnostics.Debug.WriteLine($"  - TemporaryTablespace: {User.TemporaryTablespace} → {tempTablespaceToUpdate}");

                    await _userService.UpdateUserAsync(
                        User.Username,
                        passwordToUpdate,
                        defaultTablespaceToUpdate,
                        tempTablespaceToUpdate
                    );

                    // Update User model
                    if (defaultChanged) User.DefaultTablespace = DefaultTablespace;
                    if (tempChanged) User.TemporaryTablespace = TempTablespace;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[UserDetailViewModel] Error saving: {ex.Message}");
                ErrorOccurred?.Invoke(this, $"Failed to save changes: {ex.Message}");
                throw;
            }
            finally
            {
                IsBusy = false;
            }
        }

        public async Task DropUserAsync()
        {
            if (User == null)
                throw new InvalidOperationException("No user loaded");

            try
            {
                IsBusy = true;
                System.Diagnostics.Debug.WriteLine($"[UserDetailViewModel] Dropping user {User.Username}");

                await _userService.DeleteUserAsync(User.Username);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[UserDetailViewModel] Error dropping user: {ex.Message}");
                ErrorOccurred?.Invoke(this, $"Failed to drop user: {ex.Message}");
                throw;
            }
            finally
            {
                IsBusy = false;
            }
        }

        // ============================================================================
        // OBJECT PRIVILEGES METHODS
        // ============================================================================

        partial void OnSelectedDatabaseObjectChanged(DatabaseObject? value)
        {
            System.Diagnostics.Debug.WriteLine($"[UserDetailViewModel] SelectedDatabaseObject changed to: {value?.Owner}.{value?.Name ?? "null"}");

            OnPropertyChanged(nameof(IsColumnPermissionsEnabled));

            if (value != null)
            {
                var applicablePrivileges = GetPrivilegesForObjectType(value.Type);
                Privileges.Clear();
                foreach (var priv in applicablePrivileges)
                {
                    Privileges.Add(priv);
                }

                string qualifiedName = string.IsNullOrEmpty(value.Owner)
                    ? value.Name
                    : $"{value.Owner}.{value.Name}";

                _ = LoadTableColumnsAsync(qualifiedName);
                _ = LoadCurrentObjectPrivilegesAsync(value);
            }
            else
            {
                Privileges.Clear();
                CurrentColumns.Clear();
                DisplayObjectCurrentPrivilege.Clear();
                OnPropertyChanged(nameof(DisplayObjectCurrentPrivilege));
            }

            foreach (var privilege in Privileges)
            {
                privilege.IsChecked = false;
            }
        }

        public async Task LoadPrivilegesData()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[UserDetailViewModel] LoadPrivilegesData - Page {ObjectsCurrentPage}, Type: {SelectedObjectType}, System: {ShowSystemObjects}");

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

                System.Diagnostics.Debug.WriteLine($"[UserDetailViewModel] Loaded {objects.Count} objects, Page {ObjectsCurrentPage}/{ObjectsTotalPages}");
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Failed to load database objects: {ex.Message}");
            }
        }

        public async Task GrantPrivilegesAsync(DatabaseObject dbObject, List<PrivilegeItem> privileges, List<string> grantOptionPrivileges)
        {
            if (User == null) return;

            try
            {
                IsBusy = true;
                int grantCount = 0;

                string objectName = string.IsNullOrEmpty(dbObject.Owner)
                    ? dbObject.Name
                    : $"{dbObject.Owner}.{dbObject.Name}";

                foreach (var privilege in privileges)
                {
                    bool withGrant = grantOptionPrivileges.Contains(privilege.Name, StringComparer.OrdinalIgnoreCase);

                    var columns = privilege.GrantedColumns ?? new List<string>();
                    bool hasColumns = columns.Count > 0 && privilege.SupportsColumnLevel;

                    if (!hasColumns)
                    {
                        await _privilegeService.GrantObjectPrivilegeAsync(
                            User.Username, objectName, privilege.Name, withGrant);
                        grantCount++;
                    }
                    else
                    {
                        string columnsPart = string.Join(", ", columns);
                        await _privilegeService.GrantColumnPrivilegeAsync(
                            User.Username, objectName, columnsPart, privilege.Name, withGrant);
                        grantCount++;
                    }
                }

                await LoadAllCurrentObjectPrivilegesAsync();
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
            if (User == null) return;

            try
            {
                IsBusy = true;
                int revokeCount = 0;

                string objectName = string.IsNullOrEmpty(dbObject.Owner)
                    ? dbObject.Name
                    : $"{dbObject.Owner}.{dbObject.Name}";

                foreach (var privilege in privileges)
                {
                    await _privilegeService.RevokeObjectPrivilegeAsync(User.Username, objectName, privilege.Name);
                    revokeCount++;
                }

                foreach (var privilege in Privileges.Where(p => privileges.Any(pr => pr.Name == p.Name)))
                {
                    privilege.IsChecked = false;
                }

                await LoadAllCurrentObjectPrivilegesAsync();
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

        public async Task LoadCurrentObjectPrivilegesAsync(DatabaseObject dbObject)
        {
            if (User == null) return;

            try
            {
                // Query real-time privileges cho user trên object này
                var existingPrivileges = await _metadataService.GetExistingPrivilegesAsync(User.Username);

                DisplayObjectCurrentPrivilege.Clear();

                string qualifiedName = $"{dbObject.Owner}.{dbObject.Name}".ToUpper();

                foreach (var priv in existingPrivileges)
                {
                    // PrivilegeSql format: "SELECT ON OWNER.TABLE_NAME"
                    if (priv.PrivilegeSql.EndsWith(qualifiedName, StringComparison.OrdinalIgnoreCase))
                    {
                        string display = priv.PrivilegeSql;
                        if (priv.WithGrantOption)
                        {
                            display += " (WITH GRANT OPTION)";
                        }
                        DisplayObjectCurrentPrivilege.Add(display);
                    }
                }

                OnPropertyChanged(nameof(DisplayObjectCurrentPrivilege));

                System.Diagnostics.Debug.WriteLine($"[UserDetailViewModel] User {User.Username} has {DisplayObjectCurrentPrivilege.Count} privileges on {qualifiedName}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[UserDetailViewModel] Error loading current privileges: {ex.Message}");
                DisplayObjectCurrentPrivilege.Clear();
            }
        }

        public async Task LoadAllCurrentObjectPrivilegesAsync()
        {
            if (User == null) return;

            try
            {
                // Query all real-time privileges for this user
                var existingPrivileges = await _metadataService.GetExistingPrivilegesAsync(User.Username);

                DisplayAllObjectCurrentPrivileges.Clear();

                // Load ALL object privileges for this user (not filtered by selected object)
                foreach (var priv in existingPrivileges)
                {
                    string display = priv.PrivilegeSql;
                    if (priv.WithGrantOption)
                    {
                        display += " (WITH GRANT OPTION)";
                    }

                    DisplayAllObjectCurrentPrivileges.Add(display);
                }

                OnPropertyChanged(nameof(DisplayAllObjectCurrentPrivileges));

                System.Diagnostics.Debug.WriteLine($"[UserDetailViewModel] Loaded {DisplayAllObjectCurrentPrivileges.Count} all current object privileges for {User.Username}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[UserDetailViewModel] Error loading all current object privileges: {ex.Message}");
                DisplayAllObjectCurrentPrivileges.Clear();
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
                    CurrentColumns.Add(new ColumnItem { Name = column.Name });
                }

                System.Diagnostics.Debug.WriteLine($"[UserDetailViewModel] Loaded {CurrentColumns.Count} columns");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[UserDetailViewModel] Error loading columns: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private List<PrivilegeItem> GetPrivilegesForObjectType(DatabaseObjectType objectType)
        {
            return objectType switch
            {
                DatabaseObjectType.Table or DatabaseObjectType.View or DatabaseObjectType.MaterializedView => new()
                {
                    new() { Name = "SELECT" }, // Không hỗ trợ cấp quyền trên cột
                    new() { Name = "INSERT", SupportsColumnLevel = true },
                    new() { Name = "UPDATE", SupportsColumnLevel = true },
                    new() { Name = "DELETE" }, // Không hỗ trợ cấp quyền trên cột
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

        // ============================================================================
        // SYSTEM PRIVILEGES METHODS
        // ============================================================================

        public async Task LoadSystemPrivilegesAsync()
        {
            if (User == null) return;

            try
            {
                var (allPrivilegeNames, pagination) = await _privilegeService.GetAllSystemPrivilegesAsync(SysPrivCurrentPage, SysPrivPageSize);
                SysPrivTotalPages = pagination.TotalPages;

                var grantedPrivileges = await _privilegeService.GetUserSystemPrivilegesAsync(User.Username);

                SystemPrivileges.Clear();
                foreach (var name in allPrivilegeNames)
                {
                    var granted = grantedPrivileges.FirstOrDefault(p => p.Privilege == name);
                    SystemPrivileges.Add(new SystemPrivilegeItem
                    {
                        Name = name,
                        IsGranted = granted != null,
                        WithAdmin = granted?.AdminOption == "YES"
                    });
                }

                System.Diagnostics.Debug.WriteLine($"[UserDetailViewModel] Loaded {SystemPrivileges.Count} system privileges page {SysPrivCurrentPage}/{SysPrivTotalPages}");
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Failed to load system privileges: {ex.Message}");
            }
        }

        public async Task NextSystemPrivilegesPageAsync()
        {
            if (SysPrivCurrentPage < SysPrivTotalPages)
            {
                SysPrivCurrentPage++;
                await LoadSystemPrivilegesAsync();
            }
        }

        public async Task PreviousSystemPrivilegesPageAsync()
        {
            if (SysPrivCurrentPage > 1)
            {
                SysPrivCurrentPage--;
                await LoadSystemPrivilegesAsync();
            }
        }

        public async Task GrantSystemPrivilegesAsync(List<SystemPrivilegeItem> privileges, List<string> withAdminOption)
        {
            if (User == null || privileges.Count == 0) return;

            try
            {
                IsBusy = true;
                int grantCount = 0;

                foreach (var privilege in privileges)
                {
                    bool withAdmin = withAdminOption.Contains(privilege.Name, StringComparer.OrdinalIgnoreCase);
                    await _privilegeService.GrantSystemPrivilegeAsync(User.Username, privilege.Name, withAdmin);
                    grantCount++;
                }

                // Reload both list and display
                await LoadSystemPrivilegesAsync();
                await LoadCurrentSystemPrivilegesFromDatabaseAsync();

                SuccessNotification?.Invoke(this, $"Granted {grantCount} system privilege(s) successfully");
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
            if (User == null || privileges.Count == 0) return;

            try
            {
                IsBusy = true;
                int revokeCount = 0;

                foreach (var privilege in privileges)
                {
                    var existing = SystemPrivileges.FirstOrDefault(p => p.Name == privilege.Name && p.IsGranted);
                    if (existing != null)
                    {
                        await _privilegeService.RevokeSystemPrivilegeAsync(User.Username, privilege.Name);
                        revokeCount++;
                    }
                }

                // Reload both list and display
                await LoadSystemPrivilegesAsync();
                await LoadCurrentSystemPrivilegesFromDatabaseAsync();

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

        private async Task LoadCurrentSystemPrivilegesFromDatabaseAsync()
        {
            if (User == null) return;

            try
            {
                var userSystemPrivileges = await _privilegeService.GetUserSystemPrivilegesAsync(User.Username);

                DisplaySystemCurrentPrivilege.Clear();

                foreach (var priv in userSystemPrivileges)
                {
                    string display = priv.Privilege;
                    if (priv.AdminOption == "YES")
                    {
                        display += " (WITH ADMIN OPTION)";
                    }
                    DisplaySystemCurrentPrivilege.Add(display);
                }

                OnPropertyChanged(nameof(DisplaySystemCurrentPrivilege));

                System.Diagnostics.Debug.WriteLine($"[UserDetailViewModel] Loaded {DisplaySystemCurrentPrivilege.Count} current system privileges for {User.Username}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[UserDetailViewModel] Error loading current system privileges: {ex.Message}");
                DisplaySystemCurrentPrivilege.Clear();
            }
        }
    }
}
