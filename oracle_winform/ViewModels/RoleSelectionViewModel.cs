using CommunityToolkit.Mvvm.ComponentModel;
using oracle_winform.Models;
using oracle_winform.Types;
using oracle_winform.Services;
using System.Collections.ObjectModel;

namespace oracle_winform.ViewModels
{
    public partial class RoleSelectionViewModel : BaseViewModel
    {
        private readonly IRoleService _roleService;
        private readonly string _username;

        [ObservableProperty]
        private ObservableCollection<UserRole> roles = new();

        [ObservableProperty]
        private string searchText = string.Empty;

        [ObservableProperty]
        private int currentPage = 1;

        [ObservableProperty]
        private int pageSize = 20;

        [ObservableProperty]
        private int totalRoles;

        [ObservableProperty]
        private int totalPages;

        [ObservableProperty]
        private UserRole? selectedRole;

        [ObservableProperty]
        private string password = string.Empty;

        public event EventHandler<string>? ErrorOccurred;

        public RoleSelectionViewModel(IRoleService roleService, string username)
        {
            _roleService = roleService;
            _username = username;
            Title = $"Select Role for {username}";
            System.Diagnostics.Debug.WriteLine($"[RoleSelectionViewModel] Instance created for user: {username}");
        }

        public async Task SearchAsync()
        {
            CurrentPage = 1;
            await LoadRolesAsync();
        }

        public async Task LoadRolesAsync()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;

                var (roles, pagination) = await _roleService.GetUserRolesAsync(
                    username: _username,
                    search: string.IsNullOrWhiteSpace(SearchText) ? null : SearchText,
                    page: CurrentPage,
                    pageSize: PageSize
                );

                Roles.Clear();
                foreach (var role in roles)
                {
                    Roles.Add(role);
                }

                TotalRoles = pagination.TotalItems;
                TotalPages = pagination.TotalPages;

                System.Diagnostics.Debug.WriteLine($"[RoleSelectionViewModel] Loaded {Roles.Count} roles");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[RoleSelectionViewModel] Error: {ex.Message}");
                ErrorOccurred?.Invoke(this, $"Failed to load roles: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        public async Task NextPageAsync()
        {
            if (CurrentPage < TotalPages)
            {
                CurrentPage++;
                await LoadRolesAsync();
            }
        }

        public async Task PreviousPageAsync()
        {
            if (CurrentPage > 1)
            {
                CurrentPage--;
                await LoadRolesAsync();
            }
        }

        public async Task<bool> SetSelectedRoleAsync(string? password = null)
        {
            if (SelectedRole == null) return false;

            try
            {
                IsBusy = true;
                await _roleService.SetRoleAsync(SelectedRole.RoleName, password);
                System.Diagnostics.Debug.WriteLine($"[RoleSelectionViewModel] Role '{SelectedRole.RoleName}' set successfully");
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[RoleSelectionViewModel] Error setting role: {ex.Message}");
                ErrorOccurred?.Invoke(this, $"Failed to set role: {ex.Message}");
                return false;
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
