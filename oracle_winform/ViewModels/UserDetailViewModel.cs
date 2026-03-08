using CommunityToolkit.Mvvm.ComponentModel;
using oracle_winform.Models;
using oracle_winform.Services;
using System;
using System.ComponentModel;

namespace oracle_winform.ViewModels
{
    public partial class UserDetailViewModel : BaseViewModel
    {
        private readonly IUserService _userService;
        private bool _isLoading = false;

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

        // Computed property for display
        public string CreatedFormatted => CreatedAt.ToString("yyyy-MM-dd HH:mm:ss");

        public string FormTitle => $"User Details - {Username}";

        public UserDetailViewModel(IUserService userService)
        {
            _userService = userService;
            Title = "User Details";
        }

        partial void OnUserChanged(User? value)
        {
            if (value != null)
            {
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

                    SuccessNotification?.Invoke(this, "Changes saved successfully");
                }
                else
                {
                    SuccessNotification?.Invoke(this, "No changes to save");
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

                SuccessNotification?.Invoke(this, "User dropped successfully");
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
    }
}
