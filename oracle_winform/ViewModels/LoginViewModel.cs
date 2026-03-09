using oracle_winform.Models;
using oracle_winform.Types;
using oracle_winform.Services;

namespace oracle_winform.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly IOracleService _oracleService;
        private string _username = string.Empty;
        private string _password = string.Empty;
        private bool _isSysDba;
        private string _statusMessage = string.Empty;
        private bool _isStatusVisible;

        public event EventHandler<bool>? LoginCompleted;

        public LoginViewModel(IOracleService oracleService)
        {
            _oracleService = oracleService;
            Title = "Oracle Security Manager - Login";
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

        public bool IsSysDba
        {
            get => _isSysDba;
            set => SetProperty(ref _isSysDba, value);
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
            StatusMessage = "Connecting...";
            IsStatusVisible = true;

            try
            {
                var config = new OracleConnectionConfig
                {
                    Username = Username,
                    Password = Password,
                    IsSysDba = IsSysDba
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
                else
                {
                    // Ensure error message is visible
                    System.Diagnostics.Debug.WriteLine($"[LoginViewModel] Login failed: {message}");
                    IsStatusVisible = true;
                }

                return false;
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error: {ex.Message}";
                IsStatusVisible = true;
                System.Diagnostics.Debug.WriteLine($"[LoginViewModel] Exception during login: {ex.Message}");
                return false;
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
