using Microsoft.Extensions.DependencyInjection;
using oracle_winform.Services;
using oracle_winform.ViewModels;
using oracle_winform.Forms;
using oracle_winform.Forms.Patient;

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
            ApplicationConfiguration.Initialize();

            // TEMP: Open Dashboard UI directly for Project 2 phase-1 (mock flow)
            Application.Run(new DashboardForm());
            return;

            /*
            // Load database configuration from .env
            try
            {
                OracleService.LoadDatabaseConfig();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to load database configuration:\n{ex.Message}\n\nPlease ensure .env file exists with ORACLE_HOST, ORACLE_PORT, and ORACLE_SERVICE_NAME.",
                    "Configuration Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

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
                    // Login successful
                    var currentUser = loginForm.Username;
                    var isSysDba = loginForm.IsSysDba;

                    // If normal user, show role selection dialog
                    if (!isSysDba)
                    {
                        var roleService = ServiceProvider.GetRequiredService<IRoleService>();
                        var roleSelectionViewModel = new RoleSelectionViewModel(roleService, currentUser);
                        var roleSelectionDialog = new RoleSelectionDialog(roleSelectionViewModel);

                        var roleResult = roleSelectionDialog.ShowDialog();
                        
                        // Allow user to skip role selection (Cancel) and use direct privileges
                        if (roleResult == DialogResult.Abort) // User explicitly cancelled login
                        {
                            continue; // Go back to login
                        }
                    }

                    // Show HomeForm
                    var homeForm = new HomeForm(ServiceProvider, currentUser);
                    
                    Application.Run(homeForm);
                    
                    if (homeForm.DialogResult != DialogResult.OK)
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
            */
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
            services.AddTransient<UserDetailViewModel>();

            // Register Forms
            services.AddTransient<LoginForm>();
            //services.AddTransient<RolesForm>();
            //services.AddTransient<RoleDetailForm>();
            services.AddTransient<UsersForm>();
            //services.AddTransient<UserDetailForm>();
        }
    }
}
