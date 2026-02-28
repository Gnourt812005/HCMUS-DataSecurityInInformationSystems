using CommunityToolkit.Mvvm.Input;
using oracle_access_control.Models;
using oracle_access_control.Services;
using oracle_access_control.Views;

namespace oracle_access_control.ViewModels
{
    public partial class LoginViewModel : BaseViewModel
    {
        private readonly IOracleService _oracleService;
        private readonly IServiceProvider _serviceProvider;
        private string _host = string.Empty;
        private string _port = string.Empty;
        private string _serviceName = string.Empty;
        private string _username = string.Empty;
        private string _password = string.Empty;
        private bool _isNormalRole = true;
        private bool _isSysDbaRole;
        private string _statusMessage = string.Empty;
        private bool _isStatusVisible;
        private Color _statusColor = Colors.Green;

        public LoginViewModel(IOracleService oracleService, IServiceProvider serviceProvider)
        {
            _oracleService = oracleService;
            _serviceProvider = serviceProvider;
            Title = "Oracle Security Manager";

            LoadEnvironmentVariables();
        }

        public string Host
        {
            get => _host;
            set => SetProperty(ref _host, value);
        }

        public string Port
        {
            get => _port;
            set => SetProperty(ref _port, value);
        }

        public string ServiceName
        {
            get => _serviceName;
            set => SetProperty(ref _serviceName, value);
        }

        public string Username
        {
            get => _username;
            set => SetProperty(ref _username, value);
        }

        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        public bool IsNormalRole
        {
            get => _isNormalRole;
            set
            {
                if (SetProperty(ref _isNormalRole, value) && value)
                {
                    IsSysDbaRole = false;
                }
            }
        }

        public bool IsSysDbaRole
        {
            get => _isSysDbaRole;
            set
            {
                if (SetProperty(ref _isSysDbaRole, value) && value)
                {
                    IsNormalRole = false;
                }
            }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public bool IsStatusVisible
        {
            get => _isStatusVisible;
            set => SetProperty(ref _isStatusVisible, value);
        }

        public Color StatusColor
        {
            get => _statusColor;
            set => SetProperty(ref _statusColor, value);
        }

        private void LoadEnvironmentVariables()
        {
            try
            {
                DotNetEnv.Env.Load();
                Host = Environment.GetEnvironmentVariable("DB_HOST") ?? "localhost";
                Port = Environment.GetEnvironmentVariable("DB_PORT") ?? "1521";
                ServiceName = Environment.GetEnvironmentVariable("DB_SERVICE_NAME") ?? "xepdb1";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Warning: Could not load .env file - {ex.Message}";
                IsStatusVisible = true;
                StatusColor = Colors.Orange;
            }
        }

        [RelayCommand(CanExecute = nameof(CanConnect))]
        private async Task ConnectAsync()
        {
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
            {
                StatusMessage = "Please enter username and password";
                StatusColor = Colors.Red;
                IsStatusVisible = true;
                return;
            }

            IsBusy = true;
            IsStatusVisible = false;

            try
            {
                var config = new OracleConnectionConfig
                {
                    Host = Host,
                    Port = Port,
                    ServiceName = ServiceName,
                    Username = Username,
                    Password = Password,
                    IsSysDba = IsSysDbaRole
                };

                var (success, message) = await _oracleService.TestConnectionAsync(config);

                StatusMessage = message;
                StatusColor = success ? Colors.Green : Colors.Red;
                IsStatusVisible = true;

                if (success)
                {
                    System.Diagnostics.Debug.WriteLine("[LoginViewModel] ? Test connection successful, initializing persistent connection...");
                    
                    // Initialize persistent connection for the application
                    _oracleService.InitializeConnection(config);
                    
                    System.Diagnostics.Debug.WriteLine("[LoginViewModel] ? Persistent connection initialized");
                    
                    await Task.Delay(1500);

                    // Create and configure AppShell
                    var appShell = _serviceProvider.GetRequiredService<AppShell>();
                    appShell.SetConnectionInfo(Username, ServiceName);

                    System.Diagnostics.Debug.WriteLine("[LoginViewModel] Navigating to AppShell...");
                    
                    // Navigate to AppShell (which shows UsersPage by default)
                    Application.Current!.MainPage = appShell;
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error: {ex.Message}";
                StatusColor = Colors.Red;
                IsStatusVisible = true;
            }
            finally
            {
                IsBusy = false;
            }
        }

        private bool CanConnect() => !IsBusy;
    }
    
}


