using oracle_winform.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace oracle_winform.Forms
{
    public partial class LoginForm : Form
    {
        private readonly LoginViewModel _viewModel;
        private readonly IServiceProvider _serviceProvider;

        public string Username => _viewModel.Username;
        public bool IsSysDba => _viewModel.IsSysDba;

        public LoginForm(LoginViewModel viewModel, IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _viewModel = viewModel;
            _serviceProvider = serviceProvider;

            SetupDataBindings();
            SetupEvents();
        }

        private void SetupDataBindings()
        {
            // Bind TextBoxes to ViewModel properties
            txtUsername.DataBindings.Add("Text", _viewModel, nameof(_viewModel.Username), false, DataSourceUpdateMode.OnPropertyChanged);
            txtPassword.DataBindings.Add("Text", _viewModel, nameof(_viewModel.Password), false, DataSourceUpdateMode.OnPropertyChanged);
            chkIsSysDba.DataBindings.Add("Checked", _viewModel, nameof(_viewModel.IsSysDba), false, DataSourceUpdateMode.OnPropertyChanged);

            // Bind Status Label
            lblStatus.DataBindings.Add("Text", _viewModel, nameof(_viewModel.StatusMessage), false, DataSourceUpdateMode.OnPropertyChanged);
            lblStatus.DataBindings.Add("Visible", _viewModel, nameof(_viewModel.IsStatusVisible), false, DataSourceUpdateMode.OnPropertyChanged);

            // Bind Button enabled state and status color via PropertyChanged event
            _viewModel.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(_viewModel.IsBusy))
                {
                    btnConnect.Enabled = !_viewModel.IsBusy;
                }
                else if (e.PropertyName == nameof(_viewModel.StatusMessage))
                {
                    // Color code the status message
                    if (_viewModel.StatusMessage.Contains("success", StringComparison.OrdinalIgnoreCase) ||
                        _viewModel.StatusMessage.Contains("connected", StringComparison.OrdinalIgnoreCase))
                    {
                        lblStatus.ForeColor = Color.Green;
                    }
                    else if (_viewModel.StatusMessage.Contains("error", StringComparison.OrdinalIgnoreCase) ||
                             _viewModel.StatusMessage.Contains("failed", StringComparison.OrdinalIgnoreCase) ||
                             _viewModel.StatusMessage.Contains("invalid", StringComparison.OrdinalIgnoreCase))
                    {
                        lblStatus.ForeColor = Color.Red;
                    }
                    else
                    {
                        lblStatus.ForeColor = Color.DarkOrange;
                    }
                }
            };
        }

        private void SetupEvents()
        {
            _viewModel.LoginCompleted += OnLoginCompleted;
        }

        private async void BtnConnect_Click(object sender, EventArgs e)
        {
            btnConnect.Enabled = false;
            btnConnect.Text = "Connecting...";

            try
            {
                await _viewModel.ConnectAsync();
            }
            finally
            {
                btnConnect.Enabled = true;
                btnConnect.Text = "Connect";
            }
        }

        private void OnLoginCompleted(object? sender, bool success)
        {
            if (success)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _viewModel.LoginCompleted -= OnLoginCompleted;
            base.OnFormClosing(e);
        }
    }
}

