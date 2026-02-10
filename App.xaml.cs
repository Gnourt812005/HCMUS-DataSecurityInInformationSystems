using Microsoft.Extensions.DependencyInjection;
using oracle_access_control.Views;

namespace oracle_access_control
{
    public partial class App : Application
    {
        public App(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            MainPage = serviceProvider.GetRequiredService<LoginPage>();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(MainPage!);
        }
    }
}