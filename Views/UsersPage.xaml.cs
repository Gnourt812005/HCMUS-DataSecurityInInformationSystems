using oracle_access_control.ViewModels;

namespace oracle_access_control.Views
{
    public partial class UsersPage : ContentPage
    {
        public UsersPage(UsersViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
