using CommunityToolkit.Mvvm.Input;

namespace oracle_access_control.ViewModels
{
	public partial class CreateUserViewModel : BaseViewModel
	{
		public CreateUserViewModel()
		{
			Title = "Create New User";
		}

		[RelayCommand]
		async Task GoBackAsync()
		{
			await Shell.Current.GoToAsync("..");
		}

		[RelayCommand]
		async Task SaveUserAsync()
		{
			// TODO: Implement save logic
			await Shell.Current.GoToAsync("..");
		}
	}
}
