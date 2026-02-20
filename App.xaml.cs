using Microsoft.Extensions.DependencyInjection;
using oracle_access_control.Views;

namespace oracle_access_control
{
    public partial class App : Application
    {
        public App(IServiceProvider serviceProvider)
        {
            InitializeComponent();

            // Start with LoginPage (not in Shell)
            MainPage = serviceProvider.GetRequiredService<LoginPage>();
        }
    }
}