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
        private readonly IUserService _userService;
        private readonly IMetadataService _metadataService;
        private readonly IPrivilegeService _privilegeService;

        [ObservableProperty]
        private string _roleName = string.Empty;

        [ObservableProperty]
        private bool _hasPassword;

        [ObservableProperty]
        private string _password = string.Empty;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsGeneralTabActive), nameof(IsUsersTabActive))]
        private string _selectedTab;

        [ObservableProperty]
        private ObservableCollection<string> _availableUsers = new();

        [ObservableProperty]
        private ObservableCollection<string> _assignedUsers = new();

        public bool IsGeneralTabActive => SelectedTab == "General";
        public bool IsUsersTabActive => SelectedTab == "Users";

        public CreateRoleViewModel(IRoleService roleService, IUserService userService, IMetadataService metadataService, IPrivilegeService privilegeService)
        {
            _roleService = roleService;
            _userService = userService;
            _metadataService = metadataService;
            _privilegeService = privilegeService;

            Title = "Create New Role";
            _selectedTab = "General";

            // Load initial data
            _ = LoadInitialDataAsync();
        }

        private async Task LoadInitialDataAsync()
        {
            try
            {
                IsBusy = true;
                await LoadUsersDataAsync();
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
        // DATA LOADING
        // =============================================================================
        private async Task LoadUsersDataAsync()
        {
            try
            {
                // Load all users (not filtered by role)
                var (users, _) = await _userService.GetUsersAsync(
                    search: null,
                    roleName: null,
                    page: 1,
                    pageSize: 1000
                );

                AvailableUsers.Clear();
                foreach (var user in users)
                {
                    AvailableUsers.Add(user.Username);
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", $"Failed to load users data: {ex.Message}", "OK");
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
    }
}
