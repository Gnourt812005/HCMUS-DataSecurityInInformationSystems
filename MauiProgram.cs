using Microsoft.Extensions.Logging;
using oracle_access_control.Services;
using oracle_access_control.ViewModels;
using oracle_access_control.Views;

namespace oracle_access_control
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            // Register Services
            builder.Services.AddSingleton<IOracleService, OracleService>();
            builder.Services.AddSingleton<IUserService, UserService>();
            builder.Services.AddSingleton<IRoleService, RoleService>();
            builder.Services.AddSingleton<IPrivilegeService, PrivilegeService>();
            builder.Services.AddSingleton<IMetadataService, MetadataService>();

            // Register ViewModels
            builder.Services.AddSingleton<LoginViewModel>();
            builder.Services.AddTransient<UsersViewModel>();
            builder.Services.AddTransient<UserDetailViewModel>();
            builder.Services.AddTransient<RolesViewModel>();
            builder.Services.AddTransient<RoleDetailViewModel>();
            builder.Services.AddTransient<ComponentShowcaseViewModel>();
            builder.Services.AddTransient<CreateUserViewModel>();
            builder.Services.AddTransient<CreateRoleViewModel>();

            // Register Views
            builder.Services.AddSingleton<LoginPage>();
            builder.Services.AddSingleton<AppShell>();
            builder.Services.AddTransient<UsersPage>();
            builder.Services.AddTransient<UserDetailPage>();
            builder.Services.AddTransient<RolesPage>();
            builder.Services.AddTransient<RoleDetailPage>();
            builder.Services.AddTransient<ComponentShowcasePage>();
            builder.Services.AddTransient<CreateUserPage>();
            builder.Services.AddTransient<CreateRolePage>();

            var app = builder.Build();

            return app;
        }
    }
}
