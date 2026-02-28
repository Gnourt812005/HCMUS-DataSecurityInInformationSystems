using oracle_access_control.ViewModels;

namespace oracle_access_control.Views
{
    public partial class RolesPage : ContentPage
    {
        private readonly RolesViewModel _viewModel;

        public RolesPage(RolesViewModel viewModel)
        {
            System.Diagnostics.Debug.WriteLine("[RolesPage] Constructor called");
            InitializeComponent();
            BindingContext = viewModel;
            _viewModel = viewModel;
            System.Diagnostics.Debug.WriteLine("[RolesPage] BindingContext set");
        }

        protected override async void OnAppearing()
        {
            System.Diagnostics.Debug.WriteLine("==========================================");
            System.Diagnostics.Debug.WriteLine("[RolesPage] OnAppearing - Page is appearing");
            base.OnAppearing();

            System.Diagnostics.Debug.WriteLine("[RolesPage] Calling LoadRolesCommand...");
            await _viewModel.LoadRolesCommand.ExecuteAsync(null);
            System.Diagnostics.Debug.WriteLine("[RolesPage] LoadRolesCommand completed");
            System.Diagnostics.Debug.WriteLine("==========================================");
        }
    }
}

