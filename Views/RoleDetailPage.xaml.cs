using oracle_access_control.ViewModels;

namespace oracle_access_control.Views
{
    public partial class RoleDetailPage : ContentView
    {
        public RoleDetailPage(RoleDetailViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
