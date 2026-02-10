using oracle_access_control.ViewModels;

namespace oracle_access_control.Views
{
    public partial class UsersPage : ContentView
    {
        public UsersPage(UsersViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
