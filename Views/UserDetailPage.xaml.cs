using oracle_access_control.ViewModels;

namespace oracle_access_control.Views
{
    public partial class UserDetailPage : ContentView
    {
        public UserDetailPage(UserDetailViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
