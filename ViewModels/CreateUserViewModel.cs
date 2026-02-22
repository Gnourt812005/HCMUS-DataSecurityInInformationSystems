using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using oracle_access_control.Models;

namespace oracle_access_control.ViewModels
{
	public partial class CreateUserViewModel : BaseViewModel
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
		int status = 0;

		[ObservableProperty]
		string defaultTablespace = "USERS";

		[ObservableProperty]
		string temporaryTablespace = "TEMP";

		[ObservableProperty]
		string profile = "DEFAULT";

        public CreateUserViewModel()
		{
			Title = "Create New User";
            User = new User();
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
					{"SaveUser", User }
				});
			}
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
