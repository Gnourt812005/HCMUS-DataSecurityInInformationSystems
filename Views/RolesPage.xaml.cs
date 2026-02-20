using oracle_access_control.ViewModels;

namespace oracle_access_control.Views
{
    public partial class RolesPage : ContentPage
    {
        public RolesPage(RolesViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
