namespace oracle_winform.Forms
{
    public partial class CreateRoleDialog : Form
    {
        public string RoleName => txtRoleName.Text.Trim();
        public string? Password => chkHasPassword.Checked && !string.IsNullOrWhiteSpace(txtPassword.Text) 
            ? txtPassword.Text 
            : null;

        public CreateRoleDialog()
        {
            InitializeComponent();
        }

        private void ChkHasPassword_CheckedChanged(object? sender, EventArgs e)
        {
            lblPassword.Visible = chkHasPassword.Checked;
            txtPassword.Visible = chkHasPassword.Checked;

            // Adjust form height
            this.ClientSize = chkHasPassword.Checked 
                ? new Size(420, 280) 
                : new Size(420, 210);

            // Reposition buttons
            int buttonY = chkHasPassword.Checked ? 225 : 155;
            btnCreate.Location = new Point(210, buttonY);
            btnCancel.Location = new Point(315, buttonY);
        }

        private void BtnCreate_Click(object? sender, EventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(txtRoleName.Text))
            {
                MessageBox.Show("Role name is required.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRoleName.Focus();
                return;
            }

            if (chkHasPassword.Checked && string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Password is required when 'Password Required' is checked.", 
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            if (chkHasPassword.Checked && txtPassword.Text.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters long.", 
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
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
