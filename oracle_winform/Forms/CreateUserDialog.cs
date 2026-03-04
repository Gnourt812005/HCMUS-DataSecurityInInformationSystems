namespace oracle_winform.Forms
{
    public partial class CreateUserDialog : Form
    {
        public string Username => txtUsername.Text.Trim();
        public string Password => txtPassword.Text;
        public string? DefaultTablespace => string.IsNullOrWhiteSpace(txtDefaultTablespace.Text) ? null : txtDefaultTablespace.Text.Trim();
        public string? TemporaryTablespace => string.IsNullOrWhiteSpace(txtTempTablespace.Text) ? null : txtTempTablespace.Text.Trim();

        public CreateUserDialog()
        {
            InitializeComponent();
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
