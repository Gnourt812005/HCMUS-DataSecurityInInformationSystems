using oracle_access_control.ViewModels;

namespace oracle_access_control.Views
{
    public partial class CreateRolePage : ContentPage
    {
        public CreateRolePage(CreateRoleViewModel viewmodel)
        {
            InitializeComponent();
            BindingContext = viewmodel;
        }
    }
}