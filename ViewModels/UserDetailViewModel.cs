using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using oracle_access_control.Models;

namespace oracle_access_control.ViewModels
{
    [QueryProperty(nameof(User), "SelectedUser")]
    public partial class UserDetailViewModel : BaseViewModel
    {
        [ObservableProperty]
        User user;

        [ObservableProperty]
        private string username;

        [ObservableProperty]
        string password;

        [ObservableProperty]
        string confirmedPassword;

        [ObservableProperty]
        int status;

        [ObservableProperty]
        string defaultTablespace;

        [ObservableProperty]
        string temporaryTablespace;

        [ObservableProperty]
        string profile;


        public UserDetailViewModel()
        {
            Title = "User Detail";
            user = new User();
        }

        partial void OnUserChanged(User value)
        {
            if (value != null)
            {
                Title = $"User: {value.Username}";
                user = value;
                Username = value.Username;
                Status = value.Status;
                DefaultTablespace = value.DefaultTablespace;
                TemporaryTablespace = value.TemporaryTablespace;
                Profile = value.Profile;
            }
        }


        [RelayCommand]
        async Task SaveUserAsync()
        {
            if (Password == ConfirmedPassword)
            {
                User.Username = Username;
                User.Password = Password;
                User.Status = Status;
                User.DefaultTablespace = DefaultTablespace;
                User.TemporaryTablespace = TemporaryTablespace;
                User.Profile = Profile;

                await Shell.Current.DisplayAlert("Successful", "Save successfull", "OK");
                await Shell.Current.GoToAsync("..", new Dictionary<string, object>
                {
                    {"UpdateUser", User }
                });
            }
            else await Shell.Current.DisplayAlert("Fail", "Passwords do not match", "OK");
        }

        [RelayCommand]
        async Task DropUserAsync()
        {
            await Shell.Current.GoToAsync("..", new Dictionary<string, object>
            {
                {"DeletedUser", User }
            });
        }

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsGeneralTabActive), nameof(IsUsersTabActive), nameof(IsPrivilegesTabActive))]
        private string selectedTab = "General";
        [RelayCommand]
        async Task SelectTab(string tabName)
        {
            SelectedTab = tabName;
        }

        public bool IsGeneralTabActive => SelectedTab == "General";
        public bool IsUsersTabActive => SelectedTab == "Roles";
        public bool IsPrivilegesTabActive => SelectedTab == "Privileges";


    }
}
