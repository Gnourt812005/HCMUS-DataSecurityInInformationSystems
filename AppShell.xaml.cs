using Microsoft.Extensions.DependencyInjection;
using oracle_access_control.Views;
using oracle_access_control.ViewModels;

namespace oracle_access_control
{
    public partial class AppShell : Shell
    {
        public static readonly BindableProperty CurrentUserProperty =
            BindableProperty.Create(nameof(CurrentUser), typeof(string), typeof(AppShell), "Guest");

        public static readonly BindableProperty ServiceNameProperty =
            BindableProperty.Create(nameof(ServiceName), typeof(string), typeof(AppShell), string.Empty);

        public string CurrentUser
        {
            get => (string)GetValue(CurrentUserProperty);
            set => SetValue(CurrentUserProperty, value);
        }

        public string ServiceName
        {
            get => (string)GetValue(ServiceNameProperty);
            set => SetValue(ServiceNameProperty, value);
        }

        public AppShell()
        {
            InitializeComponent();

            // Register routes for navigation
            Routing.RegisterRoute(nameof(UserDetailPage), typeof(UserDetailPage));
            Routing.RegisterRoute(nameof(RoleDetailPage), typeof(RoleDetailPage));
            Routing.RegisterRoute(nameof(CreateUserPage), typeof(CreateUserPage));
            Routing.RegisterRoute(nameof(CreateRolePage), typeof(CreateRolePage));
        }

        public void SetConnectionInfo(string username, string serviceName)
        {
            CurrentUser = username;
            ServiceName = serviceName;
        }

        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            var serviceProvider = Application.Current!.Handler!.MauiContext!.Services;
            var loginViewModel = serviceProvider.GetRequiredService<LoginViewModel>();
            Application.Current.MainPage = new LoginPage(loginViewModel);
        }
    }
}
