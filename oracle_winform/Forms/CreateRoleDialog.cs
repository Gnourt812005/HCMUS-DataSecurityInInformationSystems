namespace oracle_winform.Forms
{
    public partial class CreateRoleDialog : Form
    {
        private Label lblTitle;
        private Label lblRoleName;
        private TextBox txtRoleName;
        private CheckBox chkHasPassword;
        private Label lblPassword;
        private TextBox txtPassword;
        private Button btnCreate;
        private Button btnCancel;

        public string RoleName => txtRoleName.Text.Trim();
        public string? Password => chkHasPassword.Checked && !string.IsNullOrWhiteSpace(txtPassword.Text) 
            ? txtPassword.Text 
            : null;

        public CreateRoleDialog()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.lblTitle = new Label();
            this.lblRoleName = new Label();
            this.txtRoleName = new TextBox();
            this.chkHasPassword = new CheckBox();
            this.lblPassword = new Label();
            this.txtPassword = new TextBox();
            this.btnCreate = new Button();
            this.btnCancel = new Button();

            this.SuspendLayout();

            // 
            // Form
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(420, 280);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Create New Role";
            this.BackColor = Color.White;

            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = false;
            this.lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.FromArgb(33, 37, 41);
            this.lblTitle.Location = new Point(20, 20);
            this.lblTitle.Size = new Size(380, 30);
            this.lblTitle.Text = "Create New Role";
            this.lblTitle.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // lblRoleName
            // 
            this.lblRoleName.AutoSize = true;
            this.lblRoleName.Font = new Font("Segoe UI", 10F);
            this.lblRoleName.Location = new Point(20, 65);
            this.lblRoleName.Text = "Role Name:";

            // 
            // txtRoleName
            // 
            this.txtRoleName.Font = new Font("Segoe UI", 10F);
            this.txtRoleName.Location = new Point(20, 88);
            this.txtRoleName.Size = new Size(380, 25);
            this.txtRoleName.CharacterCasing = CharacterCasing.Upper;

            // 
            // chkHasPassword
            // 
            this.chkHasPassword.AutoSize = true;
            this.chkHasPassword.Font = new Font("Segoe UI", 10F);
            this.chkHasPassword.Location = new Point(20, 128);
            this.chkHasPassword.Text = "Password Required";
            this.chkHasPassword.CheckedChanged += ChkHasPassword_CheckedChanged;

            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new Font("Segoe UI", 10F);
            this.lblPassword.Location = new Point(20, 158);
            this.lblPassword.Text = "Password:";
            this.lblPassword.Visible = false;

            // 
            // txtPassword
            // 
            this.txtPassword.Font = new Font("Segoe UI", 10F);
            this.txtPassword.Location = new Point(20, 181);
            this.txtPassword.Size = new Size(380, 25);
            this.txtPassword.PasswordChar = '?';
            this.txtPassword.Visible = false;

            // 
            // btnCreate
            // 
            this.btnCreate.BackColor = Color.FromArgb(13, 110, 253);
            this.btnCreate.FlatStyle = FlatStyle.Flat;
            this.btnCreate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnCreate.ForeColor = Color.White;
            this.btnCreate.Location = new Point(210, 225);
            this.btnCreate.Size = new Size(95, 35);
            this.btnCreate.Text = "Create";
            this.btnCreate.Click += BtnCreate_Click;

            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = Color.FromArgb(108, 117, 125);
            this.btnCancel.FlatStyle = FlatStyle.Flat;
            this.btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnCancel.ForeColor = Color.White;
            this.btnCancel.Location = new Point(315, 225);
            this.btnCancel.Size = new Size(85, 35);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Click += BtnCancel_Click;

            // Add controls
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblRoleName);
            this.Controls.Add(this.txtRoleName);
            this.Controls.Add(this.chkHasPassword);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.btnCreate);
            this.Controls.Add(this.btnCancel);

            this.ResumeLayout(false);
            this.PerformLayout();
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
