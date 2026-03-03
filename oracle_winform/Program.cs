using Microsoft.Extensions.DependencyInjection;
using oracle_winform.Services;
using oracle_winform.ViewModels;
using oracle_winform.Forms;

namespace oracle_winform
{
    internal static class Program
    {
        public static IServiceProvider? ServiceProvider { get; private set; }

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // Setup Dependency Injection
            var services = new ServiceCollection();
            ConfigureServices(services);
            ServiceProvider = services.BuildServiceProvider();

            // Application loop - keep running until user closes login form
            while (true)
            {
                // Show LoginForm
                var loginForm = ServiceProvider.GetRequiredService<LoginForm>();
                
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    // Login successful - show HomeForm
                    var currentUser = loginForm.Username;
                    var homeForm = new HomeForm(ServiceProvider, currentUser);
                    
                    var homeResult = homeForm.ShowDialog();
                    
                    if (homeResult != DialogResult.OK)
                    {
                        break; // Exit application
                    }
                }
                else
                {
                    // User cancelled login or closed the form - exit app
                    break;
                }
            }
        }

        private static void ConfigureServices(IServiceCollection services)
        {
            // Register Services
            services.AddSingleton<IOracleService, OracleService>();
            services.AddSingleton<IUserService, UserService>();
            services.AddSingleton<IRoleService, RoleService>();
            services.AddSingleton<IMetadataService, MetadataService>();
            services.AddSingleton<IPrivilegeService, PrivilegeService>();

            // Register ViewModels
            services.AddTransient<LoginViewModel>();
            services.AddTransient<RolesViewModel>();
            services.AddTransient<RoleDetailViewModel>();
            services.AddTransient<UsersViewModel>();

            // Register Forms
            services.AddTransient<LoginForm>();
            services.AddTransient<RolesForm>();
            services.AddTransient<RoleDetailForm>();
            services.AddTransient<UsersForm>();
        }
    }
}
