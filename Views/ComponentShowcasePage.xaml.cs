using oracle_access_control.ViewModels;

namespace oracle_access_control.Views
{
    public partial class ComponentShowcasePage : ContentPage
    {
        public ComponentShowcasePage(ComponentShowcaseViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
