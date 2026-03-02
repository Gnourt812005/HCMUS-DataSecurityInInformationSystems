using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using oracle_access_control.Models;
using oracle_access_control.Services;
using oracle_access_control.Views;
using System.Collections.ObjectModel;

namespace oracle_access_control.ViewModels
{
    [QueryProperty(nameof(SaveUser), "SaveUser")]
    [QueryProperty(nameof(DeletedUser), "DeletedUser")]
    [QueryProperty(nameof(UpdateUser), "UpdateUser")]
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

        [ObservableProperty]
        private User? saveUser;

        [ObservableProperty]
        private User? deletedUser;

        [ObservableProperty]
        private User? updateUser;

        public UsersViewModel(IUserService userService)
        {
            _userService = userService;
            Title = "User Management";
            System.Diagnostics.Debug.WriteLine("[UsersViewModel] Instance created");
        }

        [RelayCommand]
        private async Task SearchAsync()
        {
            System.Diagnostics.Debug.WriteLine($"[UsersViewModel] SearchAsync called with: '{SearchText}'");
            CurrentPage = 1; // Reset to first page
            await LoadUsersAsync();
        }

        [RelayCommand]
        private async Task LoadUsersAsync()
        {
            System.Diagnostics.Debug.WriteLine("==========================================");
            System.Diagnostics.Debug.WriteLine($"[UsersViewModel] LoadUsersAsync - START");
            System.Diagnostics.Debug.WriteLine($"[UsersViewModel] Current Page: {CurrentPage}, Page Size: {PageSize}");

            if (IsBusy)
            {
                System.Diagnostics.Debug.WriteLine("[UsersViewModel] Already loading, skipping...");
                return;
            }

            try
            {
                IsBusy = true;
                System.Diagnostics.Debug.WriteLine("[UsersViewModel] IsBusy = true");

                System.Diagnostics.Debug.WriteLine("[UsersViewModel] Calling UserService.GetUsersAsync...");
                var (users, pagination) = await _userService.GetUsersAsync(
                    search: string.IsNullOrWhiteSpace(SearchText) ? null : SearchText,
                    roleName: null,
                    page: CurrentPage,
                    pageSize: PageSize
                );

                System.Diagnostics.Debug.WriteLine($"[UsersViewModel] Received {users.Count} users from service");

                Users.Clear();
                System.Diagnostics.Debug.WriteLine("[UsersViewModel] Users collection cleared");

                foreach (var user in users)
                {
                    Users.Add(user);
                    System.Diagnostics.Debug.WriteLine($"[UsersViewModel]   Added: {user.Username} (Status: {user.Status})");
                }

                TotalUsers = pagination.TotalItems;
                TotalPages = pagination.TotalPages;

                System.Diagnostics.Debug.WriteLine($"[UsersViewModel] Updated properties:");
                System.Diagnostics.Debug.WriteLine($"[UsersViewModel]   - Users.Count: {Users.Count}");
                System.Diagnostics.Debug.WriteLine($"[UsersViewModel]   - TotalUsers: {TotalUsers}");
                System.Diagnostics.Debug.WriteLine($"[UsersViewModel]   - TotalPages: {TotalPages}");
                System.Diagnostics.Debug.WriteLine($"[UsersViewModel]   - CurrentPage: {CurrentPage}");
                System.Diagnostics.Debug.WriteLine("[UsersViewModel] LoadUsersAsync - SUCCESS");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[UsersViewModel] ERROR: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"[UsersViewModel] Stack Trace: {ex.StackTrace}");
                
                // Show error to user (you can add DisplayAlert here)
                await Shell.Current.DisplayAlert("Error", $"Failed to load users: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
                System.Diagnostics.Debug.WriteLine("[UsersViewModel] IsBusy = false");
                System.Diagnostics.Debug.WriteLine("==========================================");
            }
        }

        [RelayCommand]
        private async Task NextPageAsync()
        {
            System.Diagnostics.Debug.WriteLine($"[UsersViewModel] NextPage clicked - Current: {CurrentPage}, Total: {TotalPages}");

            if (CurrentPage < TotalPages)
            {
                CurrentPage++;
                System.Diagnostics.Debug.WriteLine($"[UsersViewModel] Moving to page {CurrentPage}");
                await LoadUsersAsync();
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("[UsersViewModel] Already on last page");
            }
        }

        [RelayCommand]
        private async Task PreviousPageAsync()
        {
            System.Diagnostics.Debug.WriteLine($"[UsersViewModel] PreviousPage clicked - Current: {CurrentPage}");

            if (CurrentPage > 1)
            {
                CurrentPage--;
                System.Diagnostics.Debug.WriteLine($"[UsersViewModel] Moving to page {CurrentPage}");
                await LoadUsersAsync();
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("[UsersViewModel] Already on first page");
            }
        }

        [RelayCommand]
        private async Task GoToCreateUserAsync()
        {
            System.Diagnostics.Debug.WriteLine("[UsersViewModel] Navigating to CreateUserPage");
            await Shell.Current.GoToAsync(nameof(CreateUserPage));
        }

        [RelayCommand]
        private async Task GoToUserDetailAsync(User? user)
        {
            if (user == null)
            {
                System.Diagnostics.Debug.WriteLine("[UsersViewModel] User is null, cannot navigate");
                return;
            }

            System.Diagnostics.Debug.WriteLine($"[UsersViewModel] Navigating to detail for user: {user.Username}");
            await Shell.Current.GoToAsync($"{nameof(UserDetailPage)}?Username={user.Username}");
        }

        // Handle when returning from CreateUserPage with new user
        partial void OnSaveUserChanged(User? value)
        {
            if (value != null)
            {
                System.Diagnostics.Debug.WriteLine($"[UsersViewModel] New user saved: {value.Username}, refreshing list...");
                _ = LoadUsersAsync(); // Refresh the list
            }
        }

        // Handle when user is deleted
        partial void OnDeletedUserChanged(User? value)
        {
            if (value != null)
            {
                System.Diagnostics.Debug.WriteLine($"[UsersViewModel] User deleted: {value.Username}, refreshing list...");
                _ = LoadUsersAsync(); // Refresh the list
            }
        }

        // Handle when user is updated
        partial void OnUpdateUserChanged(User? value)
        {
            if (value != null)
            {
                System.Diagnostics.Debug.WriteLine($"[UsersViewModel] User updated: {value.Username}, refreshing list...");
                _ = LoadUsersAsync(); // Refresh the list
            }
        }
    }
}
