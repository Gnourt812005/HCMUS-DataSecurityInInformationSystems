using CommunityToolkit.Mvvm.ComponentModel;
using oracle_winform.Models;
using oracle_winform.Types;
using oracle_winform.Services;
using System.Collections.ObjectModel;

namespace oracle_winform.ViewModels
{
    public partial class UsersViewModel : BaseViewModel
    {
        private readonly IUserService _userService;

        [ObservableProperty]
        private ObservableCollection<User> users = new();

        [ObservableProperty]
        private string searchText = string.Empty;

        [ObservableProperty]
        private int currentPage = 1;

        [ObservableProperty]
        private int pageSize = 20;

        [ObservableProperty]
        private int totalUsers;

        [ObservableProperty]
        private int totalPages;

        // Events for WinForms navigation
        public event EventHandler? CreateUserRequested;
        public event EventHandler<User>? UserDetailRequested;
        public event EventHandler<string>? ErrorOccurred;

        public UsersViewModel(IUserService userService)
        {
            _userService = userService;
            Title = "User Management";
            System.Diagnostics.Debug.WriteLine("[UsersViewModel] Instance created");
        }

        public async Task SearchAsync()
        {
            System.Diagnostics.Debug.WriteLine($"[UsersViewModel] SearchAsync called with: '{SearchText}'");
            CurrentPage = 1;
            await LoadUsersAsync();
        }

        public async Task LoadUsersAsync()
        {
            System.Diagnostics.Debug.WriteLine($"[UsersViewModel] LoadUsersAsync - Page: {CurrentPage}, Size: {PageSize}");

            if (IsBusy) return;

            try
            {
                IsBusy = true;

                var (users, pagination) = await _userService.GetUsersAsync(
                    search: string.IsNullOrWhiteSpace(SearchText) ? null : SearchText,
                    roleName: null,
                    page: CurrentPage,
                    pageSize: PageSize
                );

                Users.Clear();
                foreach (var user in users)
                {
                    Users.Add(user);
                }

                TotalUsers = pagination.TotalItems;
                TotalPages = pagination.TotalPages;

                System.Diagnostics.Debug.WriteLine($"[UsersViewModel] Loaded {Users.Count} users, Total: {TotalUsers}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[UsersViewModel] Error: {ex.Message}");
                ErrorOccurred?.Invoke(this, $"Failed to load users: {ex.Message}");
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
                await LoadUsersAsync();
            }
        }

        public async Task PreviousPageAsync()
        {
            if (CurrentPage > 1)
            {
                CurrentPage--;
                await LoadUsersAsync();
            }
        }

        public void GoToCreateUser()
        {
            System.Diagnostics.Debug.WriteLine("[UsersViewModel] CreateUserRequested event raised");
            CreateUserRequested?.Invoke(this, EventArgs.Empty);
        }

        public void GoToUserDetail(User? user)
        {
            if (user == null)
            {
                System.Diagnostics.Debug.WriteLine("[UsersViewModel] User is null, cannot navigate");
                return;
            }

            System.Diagnostics.Debug.WriteLine($"[UsersViewModel] Navigating to detail for user: {user.Username}");
            UserDetailRequested?.Invoke(this, user);
        }

        public async Task<User> CreateUserAsync(string username, string password, string? defaultTablespace = null, string? temporaryTablespace = null)
        {
            System.Diagnostics.Debug.WriteLine($"[UsersViewModel] CreateUserAsync - Username: {username}");
            System.Diagnostics.Debug.WriteLine($"[UsersViewModel]   DefaultTablespace: {defaultTablespace ?? "null"}");
            System.Diagnostics.Debug.WriteLine($"[UsersViewModel]   TemporaryTablespace: {temporaryTablespace ?? "null"}");

            try
            {
                IsBusy = true;

                // Create user with tablespace parameters
                await _userService.CreateUserAsync(username, password, defaultTablespace, temporaryTablespace);
                System.Diagnostics.Debug.WriteLine($"[UsersViewModel] User '{username}' created successfully");

                // Reload users list
                await LoadUsersAsync();

                // Return the created user
                var createdUser = Users.FirstOrDefault(u => u.Username == username);

                if (createdUser == null)
                {
                    // If not found in current page, create a placeholder
                    createdUser = new User
                    {
                        Username = username,
                        CreatedAt = DateTime.Now,
                        Status = 0
                    };
                }

                return createdUser;
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
