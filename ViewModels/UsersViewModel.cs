using CommunityToolkit.Mvvm.Input;
using oracle_access_control.Views;

namespace oracle_access_control.ViewModels
{
    public partial class UsersViewModel : BaseViewModel
    {

        [RelayCommand]
        async Task GoToCreateUserAsync()
        {
            await Shell.Current.GoToAsync(nameof(CreateUserPage));
        }
        public UsersViewModel()
        {
            Title = "User Management";
        }
    }
}
