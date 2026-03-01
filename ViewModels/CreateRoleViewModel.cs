using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using oracle_access_control.Models;
using oracle_access_control.Views.Components;
using oracle_access_control.Services;
using System.Collections.ObjectModel;

namespace oracle_access_control.ViewModels
{
    public partial class CreateRoleViewModel : BaseViewModel
    {
        private readonly IRoleService _roleService;
        private readonly IMetadataService _metadataService;
        private readonly IPrivilegeService _privilegeService;

        [ObservableProperty]
        private string _roleName = string.Empty;

        [ObservableProperty]
        private bool _hasPassword;

        [ObservableProperty]
        private string _password = string.Empty;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsGeneralTabActive), nameof(IsUsersTabActive), nameof(IsPrivilegesTabActive))]
        private string _selectedTab;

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
        [NotifyPropertyChangedFor(nameof(IsColumnPermissionsEnabled))]
        private DatabaseObject? _selectedDatabaseObject;

        // Dictionary: Key = ObjectName, Value = (Privileges, Columns, IsColumnLevel)
        private Dictionary<string, (List<string> Privileges, List<string> Columns, bool IsColumnLevel)> _pendingGrants = new();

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

        public CreateRoleViewModel(IRoleService roleService, IMetadataService metadataService, IPrivilegeService privilegeService)
        {
            _roleService = roleService;
            _metadataService = metadataService;
            _privilegeService = privilegeService;

            Title = "Create New Role";
            _selectedTab = "General";

            // Load initial data
            _ = LoadInitialDataAsync();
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

                // Uncheck all privileges when no object is selected
                foreach (var privilege in Privileges)
                {
                    privilege.PropertyChanged -= OnPrivilegeItemChanged;
                    privilege.IsChecked = false;
                    privilege.PropertyChanged += OnPrivilegeItemChanged;
                }
            }
        }

        private async Task LoadInitialDataAsync()
        {
            try
            {
                IsBusy = true;
                await LoadUsersDataAsync();
                await LoadPrivilegesDataAsync();
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", $"Failed to load initial data: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private void SelectTab(string tabName)
        {
            SelectedTab = tabName;
        }

        [RelayCommand]
        private async Task CreateAsync()
        {
            if (string.IsNullOrWhiteSpace(RoleName))
            {
                await Shell.Current.DisplayAlertAsync("Validation Error", "Role name is required", "OK");
                return;
            }

            // Validate password if HasPassword is checked
            if (HasPassword)
            {
                if (string.IsNullOrWhiteSpace(Password))
                {
                    await Shell.Current.DisplayAlertAsync("Validation Error", "Password is required when 'Has Password' is checked", "OK");
                    return;
                }

                if (!ValidatePassword(Password, out string validationError))
                {
                    await Shell.Current.DisplayAlertAsync("Validation Error", validationError, "OK");
                    return;
                }
            }

            try
            {
                IsBusy = true;
                var successMessages = new List<string>();

                // 1. Create Role
                await _roleService.CreateRoleAsync(RoleName, HasPassword ? Password : null);
                successMessages.Add($"Role '{RoleName}' created");

                // 2. Grant role to users
                var userCount = await GrantRoleToUsersAsync();
                if (userCount > 0)
                {
                    successMessages.Add($"{userCount} users assigned");
                }

                // 3. Grant privileges
                var privilegeCount = await GrantPrivilegesAsync();
                if (privilegeCount > 0)
                {
                    successMessages.Add($"{privilegeCount} privileges granted");
                }

                // Show success message
                await Shell.Current.DisplayAlertAsync(
                    "Success",
                    "Role created successfully:\n• " + string.Join("\n• ", successMessages),
                    "OK");

                // Navigate back
                await Shell.Current.GoToAsync("..");
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", $"Failed to create role: {ex.Message}", "OK");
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
            if (SelectedDatabaseObject == null)
                return;

            var selectedPrivileges = Privileges.Where(p => p.IsChecked).Select(p => p.Name).ToList();

            // If no privileges selected, remove from pending grants
            if (!selectedPrivileges.Any())
            {
                _pendingGrants.Remove(SelectedDatabaseObject.Name);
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
        // EVENT HANDLERS
        // =============================================================================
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
            try
            {
                var (availableUsers, _) = await _roleService.GetRoleDetailAsync();

                AvailableUsers.Clear();
                foreach (var user in availableUsers)
                {
                    AvailableUsers.Add(user);
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", $"Failed to load users data: {ex.Message}", "OK");
            }
        }

        private async Task LoadPrivilegesDataAsync()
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
        // PASSWORD VALIDATION
        // =============================================================================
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
        private async Task<int> GrantRoleToUsersAsync()
        {
            if (!AssignedUsers.Any()) return 0;

            int grantCount = 0;

            foreach (var username in AssignedUsers)
            {
                try
                {
                    System.Diagnostics.Debug.WriteLine($"[CreateRoleViewModel] Granting role {RoleName} to {username}");
                    await _privilegeService.GrantRoleToUserAsync(username, RoleName, withAdmin: false);
                    grantCount++;
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException($"Failed to grant role to {username}: {ex.Message}", ex);
                }
            }

            return grantCount;
        }

        // =============================================================================
        // PRIVILEGE GRANTS
        // =============================================================================
        private async Task<int> GrantPrivilegesAsync()
        {
            if (!_pendingGrants.Any()) return 0;

            int grantCount = 0;

            foreach (var (objectName, (privileges, columns, isColumnLevel)) in _pendingGrants)
            {
                try
                {
                    if (isColumnLevel && columns.Any())
                    {
                        // Grant column-level privileges
                        foreach (var column in columns)
                        {
                            foreach (var privilege in privileges.Where(p => p == "SELECT" || p == "UPDATE"))
                            {
                                System.Diagnostics.Debug.WriteLine($"[CreateRoleViewModel] Granting {privilege} on {objectName}({column}) to {RoleName}");
                                await _privilegeService.GrantColumnPrivilegeAsync(RoleName, objectName, column, privilege);
                                grantCount++;
                            }
                        }
                    }
                    else
                    {
                        // Grant object-level privileges
                        foreach (var privilege in privileges)
                        {
                            System.Diagnostics.Debug.WriteLine($"[CreateRoleViewModel] Granting {privilege} on {objectName} to {RoleName}");
                            await _privilegeService.GrantObjectPrivilegeAsync(RoleName, objectName, privilege, withGrant: false);
                            grantCount++;
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[CreateRoleViewModel] Failed to grant privileges on {objectName}: {ex.Message}");
                    throw new InvalidOperationException($"Failed to grant privileges on {objectName}: {ex.Message}", ex);
                }
            }

            System.Diagnostics.Debug.WriteLine($"[CreateRoleViewModel] Successfully granted {grantCount} privileges");
            return grantCount;
        }
    }
}
