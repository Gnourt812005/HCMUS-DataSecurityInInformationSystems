using oracle_winform.Models;
using oracle_winform.Types;
using oracle_winform.Services;

namespace oracle_winform.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly IOracleService _oracleService;
        private string _host = "localhost";
        private string _port = "1521";
        private string _serviceName = "xepdb1";
        private string _username = string.Empty;
        private string _password = string.Empty;
        private bool _isNormalRole = true;
        private bool _isSysDbaRole;
        private string _statusMessage = string.Empty;
        private bool _isStatusVisible;

        public event EventHandler<bool>? LoginCompleted;

        public LoginViewModel(IOracleService oracleService)
        {
            _oracleService = oracleService;
            Title = "Oracle Security Manager - Login";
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

        public async Task<bool> ConnectAsync()
        {
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
            {
                StatusMessage = "Please enter username and password";
                IsStatusVisible = true;
                return false;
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
                IsStatusVisible = true;

                if (success)
                {
                    System.Diagnostics.Debug.WriteLine("[LoginViewModel] Test connection successful, initializing persistent connection...");
                    
                    // Initialize persistent connection for the application
                    _oracleService.InitializeConnection(config);
                    
                    System.Diagnostics.Debug.WriteLine("[LoginViewModel] Persistent connection initialized");
                    
                    await Task.Delay(500);

                    LoginCompleted?.Invoke(this, true);
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error: {ex.Message}";
                IsStatusVisible = true;
                return false;
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
