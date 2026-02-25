using oracle_access_control.ViewModels;

namespace oracle_access_control.Views
{
    public partial class RoleDetailPage : ContentPage
    {
        public RoleDetailPage(RoleDetailViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }

        private void OnTogglePasswordVisibility(object sender, EventArgs e)
        {
            PasswordEntry.IsPassword = !PasswordEntry.IsPassword;

            // Material Icons: visibility (e8f4) and visibility_off (e8f5)
            PasswordToggleIcon.Text = PasswordEntry.IsPassword ? "\ue8f4" : "\ue8f5";
        }
    }
}
