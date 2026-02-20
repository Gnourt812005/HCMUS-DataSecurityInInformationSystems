using oracle_access_control.ViewModels;

namespace oracle_access_control.Views;

public partial class CreateUserPage : ContentPage
{
	public CreateUserPage(CreateUserViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}