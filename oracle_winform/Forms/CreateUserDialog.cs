using oracle_winform.Services;

namespace oracle_winform.Forms
{
    public partial class CreateUserDialog : Form
    {
        private readonly IMetadataService _metadataService;

        public string Username => txtUsername.Text.Trim();
        public string Password => txtPassword.Text;
        public string? DefaultTablespace => cboDefaultTablespace.SelectedItem?.ToString();
        public string? TemporaryTablespace => cboTempTablespace.SelectedItem?.ToString();

        public CreateUserDialog(IMetadataService metadataService)
        {
            InitializeComponent();
            _metadataService = metadataService;
            LoadTablespacesAsync();
        }

        private async void LoadTablespacesAsync()
        {
            try
            {
                // Load default tablespaces
                var defaultTablespaces = await _metadataService.GetDefaultTablespacesAsync();
                cboDefaultTablespace.Items.Clear();
                foreach (var ts in defaultTablespaces)
                {
                    cboDefaultTablespace.Items.Add(ts);
                }

                // Set default selection to USERS
                if (cboDefaultTablespace.Items.Contains("USERS"))
                {
                    cboDefaultTablespace.SelectedItem = "USERS";
                }
                else if (cboDefaultTablespace.Items.Count > 0)
                {
                    cboDefaultTablespace.SelectedIndex = 0;
                }

                // Load temporary tablespaces
                var tempTablespaces = await _metadataService.GetTemporaryTablespacesAsync();
                cboTempTablespace.Items.Clear();
                foreach (var ts in tempTablespaces)
                {
                    cboTempTablespace.Items.Add(ts);
                }

                // Set default selection to TEMP
                if (cboTempTablespace.Items.Contains("TEMP"))
                {
                    cboTempTablespace.SelectedItem = "TEMP";
                }
                else if (cboTempTablespace.Items.Count > 0)
                {
                    cboTempTablespace.SelectedIndex = 0;
                }

                System.Diagnostics.Debug.WriteLine($"[CreateUserDialog] Loaded {defaultTablespaces.Count} default tablespaces, {tempTablespaces.Count} temporary tablespaces");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load tablespaces: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCreate_Click(object? sender, EventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Username is required.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Password is required.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            if (txtPassword.Text.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters long.", 
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Passwords do not match.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirmPassword.Focus();
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
