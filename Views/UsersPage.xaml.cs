using oracle_access_control.ViewModels;

namespace oracle_access_control.Views
{
    public partial class UsersPage : ContentPage
    {
        private readonly UsersViewModel _viewModel;

        public UsersPage(UsersViewModel viewModel)
        {
            System.Diagnostics.Debug.WriteLine("[UsersPage] Constructor called");
            InitializeComponent();
            BindingContext = viewModel;
            _viewModel = viewModel;
            System.Diagnostics.Debug.WriteLine("[UsersPage] BindingContext set");
        }

        protected override async void OnAppearing()
        {
            System.Diagnostics.Debug.WriteLine("==========================================");
            System.Diagnostics.Debug.WriteLine("[UsersPage] OnAppearing - Page is appearing");
            base.OnAppearing();

            System.Diagnostics.Debug.WriteLine("[UsersPage] Calling LoadUsersCommand...");
            await _viewModel.LoadUsersCommand.ExecuteAsync(null);
            System.Diagnostics.Debug.WriteLine("[UsersPage] LoadUsersCommand completed");
            System.Diagnostics.Debug.WriteLine("==========================================");
        }
    }
}

