using Microsoft.Extensions.DependencyInjection;
using oracle_winform.Forms;
using oracle_winform.Forms.HospitalUser;
using oracle_winform.Services;
using oracle_winform.Services.Audit;
using oracle_winform.Services.Medical_history;
using oracle_winform.Services.Notification;
using oracle_winform.Services.Patient;
using oracle_winform.Services.PersonalInfo;
using oracle_winform.Services.Prescription;
using oracle_winform.ViewModels;
using oracle_winform.ViewModels.MedicalRecord;
using oracle_winform.ViewModels.Notification;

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

            while (true)
            {
                // Show LoginForm
                var loginForm = ServiceProvider.GetRequiredService<LoginForm>();

                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    var currentUser = loginForm.Username;
                    var isSysDba = loginForm.IsSysDba;
                    string roleName = isSysDba ? "SYSDBA" : "N/A";
                    int roleType = isSysDba ? -1 : -1;

                    if (!isSysDba)
                    {
                        var roleService = ServiceProvider.GetRequiredService<IRoleService>();
                        var roleSelectionViewModel = new RoleSelectionViewModel(roleService, currentUser);
                        var roleSelectionDialog = new RoleSelectionDialog(roleSelectionViewModel);

                        var roleResult = roleSelectionDialog.ShowDialog();
                        if (roleResult == DialogResult.Abort)
                        {
                            return;
                        }

                        roleName = roleSelectionDialog.SelectedRole?.RoleName ?? "Direct Privileges";
                        roleType = GetRoleType(roleName);
                    }
                    if (!isSysDba)
                    {
                        Application.Run(new DashboardForm(ServiceProvider!, currentUser, roleName, roleType));
                    }
                    else
                    {
                        Application.Run(new HomeForm(ServiceProvider!, currentUser));
                    }
                    ;
                }
                else
                {
                    break;
                }
            }
        }

        private static void ConfigureServices(IServiceCollection services)
        {
            services.AddSingleton<IOracleService, OracleService>();
            services.AddSingleton<IUserService, UserService>();
            services.AddSingleton<IRoleService, RoleService>();
            services.AddSingleton<IMetadataService, MetadataService>();
            services.AddSingleton<IPrivilegeService, PrivilegeService>();
            services.AddSingleton<IPatientService, PatientService>();
            services.AddSingleton<INotificationService, NotificationService>();
            services.AddSingleton<IAuditOptionService, AuditOptionService>();
            services.AddSingleton<IMedicalHistoryService, MedicalHistoryService>();
            services.AddSingleton<IHsbaDvService, HsbaDvService>();
            services.AddSingleton<IPrescriptionService, PrescriptionService>();
            services.AddSingleton<IPersonalInfoService, PersonalInfoService>();

            services.AddTransient<LoginViewModel>();
            services.AddTransient<RolesViewModel>();
            services.AddTransient<RoleDetailViewModel>();
            services.AddTransient<UsersViewModel>();
            services.AddTransient<UserDetailViewModel>();
            services.AddTransient<MedicalRecordListViewModel>();
            services.AddTransient<MedicalRecordDetailViewModel>();
            services.AddTransient<NotificationListViewModel>();

            services.AddTransient<LoginForm>();
            services.AddTransient<UsersForm>();
            services.AddTransient<HospitalUserForm>();
        }

        private static int GetRoleType(string roleName)
        {
            return roleName?.ToUpper() switch
            {
                "BENH_NHAN" => 3,
                "DIEU_PHOI_VIEN" => 0,
                "BAC_SI" => 1,
                "KY_THUAT_VIEN" => 2,
                _ => -1
            };
        }
    }
}
