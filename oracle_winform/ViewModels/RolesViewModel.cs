using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using oracle_winform.Models;
using oracle_winform.Services;
using System.Collections.ObjectModel;

namespace oracle_winform.ViewModels
{
    public partial class RolesViewModel : BaseViewModel
    {
        private readonly IRoleService _roleService;

        [ObservableProperty]
        private ObservableCollection<Role> roles = new();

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

        // Events for WinForms navigation
        public event EventHandler? CreateRoleRequested;
        public event EventHandler<Role>? RoleDetailRequested;
        public event EventHandler<string>? ErrorOccurred;

        public RolesViewModel(IRoleService roleService)
        {
            _roleService = roleService;
            Title = "Role Management";
            System.Diagnostics.Debug.WriteLine("[RolesViewModel] Instance created");
        }

        [RelayCommand]
        public async Task SearchAsync()
        {
            System.Diagnostics.Debug.WriteLine($"[RolesViewModel] SearchAsync called with: '{SearchText}'");
            CurrentPage = 1; // Reset to first page
            await LoadRolesAsync();
        }

        [RelayCommand]
        public async Task LoadRolesAsync()
        {
            System.Diagnostics.Debug.WriteLine("==========================================");
            System.Diagnostics.Debug.WriteLine($"[RolesViewModel] LoadRolesAsync - START");
            System.Diagnostics.Debug.WriteLine($"[RolesViewModel] Current Page: {CurrentPage}, Page Size: {PageSize}");

            if (IsBusy)
            {
                System.Diagnostics.Debug.WriteLine("[RolesViewModel] Already loading, skipping...");
                return;
            }

            try
            {
                IsBusy = true;
                System.Diagnostics.Debug.WriteLine("[RolesViewModel] IsBusy = true");

                System.Diagnostics.Debug.WriteLine("[RolesViewModel] Calling RoleService.GetRolesAsync...");
                var (roles, pagination) = await _roleService.GetRolesAsync(
                    search: string.IsNullOrWhiteSpace(SearchText) ? null : SearchText,
                    page: CurrentPage,
                    pageSize: PageSize
                );

                System.Diagnostics.Debug.WriteLine($"[RolesViewModel] Received {roles.Count} roles from service");

                Roles.Clear();
                System.Diagnostics.Debug.WriteLine("[RolesViewModel] Roles collection cleared");

                foreach (var role in roles)
                {
                    Roles.Add(role);
                    System.Diagnostics.Debug.WriteLine($"[RolesViewModel]   Added: {role.Name} (Users: {role.GrantedUsers})");
                }

                TotalRoles = pagination.TotalItems;
                TotalPages = pagination.TotalPages;

                System.Diagnostics.Debug.WriteLine($"[RolesViewModel] Updated properties:");
                System.Diagnostics.Debug.WriteLine($"[RolesViewModel]   - Roles.Count: {Roles.Count}");
                System.Diagnostics.Debug.WriteLine($"[RolesViewModel]   - TotalRoles: {TotalRoles}");
                System.Diagnostics.Debug.WriteLine($"[RolesViewModel]   - TotalPages: {TotalPages}");
                System.Diagnostics.Debug.WriteLine($"[RolesViewModel]   - CurrentPage: {CurrentPage}");
                System.Diagnostics.Debug.WriteLine("[RolesViewModel] LoadRolesAsync - SUCCESS");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[RolesViewModel] ERROR: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"[RolesViewModel] Stack Trace: {ex.StackTrace}");

                // Raise event for WinForms to show error
                ErrorOccurred?.Invoke(this, $"Failed to load roles: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
                System.Diagnostics.Debug.WriteLine("[RolesViewModel] IsBusy = false");
                System.Diagnostics.Debug.WriteLine("==========================================");
            }
        }

        [RelayCommand]
        public async Task NextPageAsync()
        {
            System.Diagnostics.Debug.WriteLine($"[RolesViewModel] NextPage clicked - Current: {CurrentPage}, Total: {TotalPages}");

            if (CurrentPage < TotalPages)
            {
                CurrentPage++;
                System.Diagnostics.Debug.WriteLine($"[RolesViewModel] Moving to page {CurrentPage}");
                await LoadRolesAsync();
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("[RolesViewModel] Already on last page");
            }
        }

        [RelayCommand]
        public async Task PreviousPageAsync()
        {
            System.Diagnostics.Debug.WriteLine($"[RolesViewModel] PreviousPage clicked - Current: {CurrentPage}");

            if (CurrentPage > 1)
            {
                CurrentPage--;
                System.Diagnostics.Debug.WriteLine($"[RolesViewModel] Moving to page {CurrentPage}");
                await LoadRolesAsync();
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("[RolesViewModel] Already on first page");
            }
        }

        [RelayCommand]
        public void GoToCreateRole()
        {
            System.Diagnostics.Debug.WriteLine("[RolesViewModel] CreateRoleRequested event raised");
            CreateRoleRequested?.Invoke(this, EventArgs.Empty);
        }

        [RelayCommand]
        public void GoToRoleDetail(Role? role)
        {
            if (role == null)
            {
                System.Diagnostics.Debug.WriteLine("[RolesViewModel] Role is null, cannot navigate");
                return;
            }

            System.Diagnostics.Debug.WriteLine($"[RolesViewModel] Navigating to detail for role: {role.Name}");
            RoleDetailRequested?.Invoke(this, role);
        }

        public async Task<Role> CreateRoleAsync(string roleName, string? password)
        {
            System.Diagnostics.Debug.WriteLine($"[RolesViewModel] CreateRoleAsync - Name: {roleName}, HasPassword: {password != null}");

            try
            {
                IsBusy = true;

                // Create role
                await _roleService.CreateRoleAsync(roleName, password);
                System.Diagnostics.Debug.WriteLine($"[RolesViewModel] Role '{roleName}' created successfully");

                // Reload roles list
                await LoadRolesAsync();

                // Return the created role
                var createdRole = Roles.FirstOrDefault(r => r.Name == roleName);

                if (createdRole == null)
                {
                    // If not found in current page, create a placeholder
                    createdRole = new Role
                    {
                        Name = roleName,
                        HasPassword = password != null,
                        Created = DateTime.Now
                    };
                }

                return createdRole;
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}


