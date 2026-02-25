using CommunityToolkit.Mvvm.Input;
using oracle_access_control.Views;
using oracle_access_control.Models;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace oracle_access_control.ViewModels
{
    [QueryProperty(nameof(SaveUser), "SaveUser")]
    [QueryProperty(nameof(DeletedUser), "DeletedUser")]
    [QueryProperty(nameof(UpdateUser), "UpdateUser")]
    public partial class UsersViewModel : BaseViewModel
    {
        [ObservableProperty]
        User saveUser;

        [ObservableProperty]
        User deletedUser;

        [ObservableProperty]
        User updateUser;

        [ObservableProperty]
        ObservableCollection<User> users = new();


        public UsersViewModel()
        {
            Title = "User Management";
            LoadSampleData();
        }

        partial void OnSaveUserChanged(User value)
        {
            if(value != null)
            {
                Users.Add(value);
            }
        }

        partial void OnDeletedUserChanged(User value)
        {
            if (value != null)
                Users.Remove(value);
        }

        partial void OnUpdateUserChanged(User value)
        {
            if (value != null)
            {
                var existingUser = Users.FirstOrDefault(u => u.Username == value.Username);
                if (existingUser != null)
                {
                    var index = Users.IndexOf(existingUser);
                    Users[index] = value;
                }
            }
        }

        void LoadSampleData()
        {
            Users.Add(
                new User
                {
                    Username = "SYSTEM",
                    Password = "123",
                    CreatedAt = DateTime.Now,
                    Status = 0,
                    DefaultTablespace = "USERS",
                    TemporaryTablespace = "TEMP",
                    Roles = {"DBA", "R_ADMIN", "CONNECT", "RESOURCE" }
                });
            Users.Add(
                new User
                {
                    Username = "DBA",
                    Password = "123",
                    CreatedAt = DateTime.Now.AddDays(-100),
                    Status = 0,
                    DefaultTablespace = "USERS",
                    TemporaryTablespace = "TEMP",
                    Roles = {"DBA"}
                });
            Users.Add(
                new User
                {
                    Username = "TEST",
                    Password = "123",
                    CreatedAt = DateTime.Now.AddDays(-50),
                    Status = 1,
                    DefaultTablespace = "USERS",
                    TemporaryTablespace = "TEMP",
                    Roles = { "R_STUDENT" }
                });
            Users.Add(
                new User
                {
                    Username = "TEACHER",
                    Password = "123",
                    CreatedAt = DateTime.Now.AddDays(-10),
                    Status = 2,
                    DefaultTablespace = "USERS",
                    TemporaryTablespace = "TEMP",
                    Roles = { "R_TEACHER" }
                });
            Users.Add(
                new User
                {
                    Username = "GUEST",
                    Password = "123",
                    CreatedAt = DateTime.Now.AddDays(-10),
                    Status = 3,
                    DefaultTablespace = "USERS",
                    TemporaryTablespace = "TEMP",
                    Roles = {"R_STUDENT"}
                });
        }

        [RelayCommand]
        async Task GoToUserDetailAsync(User user)
        {
            if (user == null)
                return;

            await Shell.Current.GoToAsync(nameof(UserDetailPage), new Dictionary<string, object>
            {
                {"SelectedUser", user }
            });
        }

        [RelayCommand]
        async Task GoToCreateUserAsync()
        {
            await Shell.Current.GoToAsync(nameof(CreateUserPage));
        }
        
    }
}
