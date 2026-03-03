namespace oracle_winform.Forms
{
    public partial class CreateUserDialog : Form
    {
        private Label lblTitle;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblConfirmPassword;
        private TextBox txtConfirmPassword;
        private Label lblDefaultTablespace;
        private TextBox txtDefaultTablespace;
        private Label lblTempTablespace;
        private TextBox txtTempTablespace;
        private Button btnCreate;
        private Button btnCancel;

        public string Username => txtUsername.Text.Trim();
        public string Password => txtPassword.Text;
        public string? DefaultTablespace => string.IsNullOrWhiteSpace(txtDefaultTablespace.Text) ? null : txtDefaultTablespace.Text.Trim();
        public string? TemporaryTablespace => string.IsNullOrWhiteSpace(txtTempTablespace.Text) ? null : txtTempTablespace.Text.Trim();

        public CreateUserDialog()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.lblTitle = new Label();
            this.lblUsername = new Label();
            this.txtUsername = new TextBox();
            this.lblPassword = new Label();
            this.txtPassword = new TextBox();
            this.lblConfirmPassword = new Label();
            this.txtConfirmPassword = new TextBox();
            this.lblDefaultTablespace = new Label();
            this.txtDefaultTablespace = new TextBox();
            this.lblTempTablespace = new Label();
            this.txtTempTablespace = new TextBox();
            this.btnCreate = new Button();
            this.btnCancel = new Button();

            this.SuspendLayout();

            // 
            // Form
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(420, 480);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Create New User";
            this.BackColor = Color.White;

            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = false;
            this.lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.FromArgb(33, 37, 41);
            this.lblTitle.Location = new Point(20, 20);
            this.lblTitle.Size = new Size(380, 30);
            this.lblTitle.Text = "Create New User";
            this.lblTitle.TextAlign = ContentAlignment.MiddleLeft;

            int yPos = 65;

            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new Font("Segoe UI", 10F);
            this.lblUsername.Location = new Point(20, yPos);
            this.lblUsername.Text = "Username:";
            yPos += 23;

            // 
            // txtUsername
            // 
            this.txtUsername.Font = new Font("Segoe UI", 10F);
            this.txtUsername.Location = new Point(20, yPos);
            this.txtUsername.Size = new Size(380, 25);
            this.txtUsername.CharacterCasing = CharacterCasing.Upper;
            yPos += 40;

            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new Font("Segoe UI", 10F);
            this.lblPassword.Location = new Point(20, yPos);
            this.lblPassword.Text = "Password:";
            yPos += 23;

            // 
            // txtPassword
            // 
            this.txtPassword.Font = new Font("Segoe UI", 10F);
            this.txtPassword.Location = new Point(20, yPos);
            this.txtPassword.Size = new Size(380, 25);
            this.txtPassword.PasswordChar = '?';
            yPos += 40;

            // 
            // lblConfirmPassword
            // 
            this.lblConfirmPassword.AutoSize = true;
            this.lblConfirmPassword.Font = new Font("Segoe UI", 10F);
            this.lblConfirmPassword.Location = new Point(20, yPos);
            this.lblConfirmPassword.Text = "Confirm Password:";
            yPos += 23;

            // 
            // txtConfirmPassword
            // 
            this.txtConfirmPassword.Font = new Font("Segoe UI", 10F);
            this.txtConfirmPassword.Location = new Point(20, yPos);
            this.txtConfirmPassword.Size = new Size(380, 25);
            this.txtConfirmPassword.PasswordChar = '?';
            yPos += 40;

            // 
            // lblDefaultTablespace
            // 
            this.lblDefaultTablespace.AutoSize = true;
            this.lblDefaultTablespace.Font = new Font("Segoe UI", 10F);
            this.lblDefaultTablespace.Location = new Point(20, yPos);
            this.lblDefaultTablespace.Text = "Default Tablespace (Optional):";
            yPos += 23;

            // 
            // txtDefaultTablespace
            // 
            this.txtDefaultTablespace.Font = new Font("Segoe UI", 10F);
            this.txtDefaultTablespace.Location = new Point(20, yPos);
            this.txtDefaultTablespace.Size = new Size(380, 25);
            this.txtDefaultTablespace.PlaceholderText = "USERS";
            yPos += 40;

            // 
            // lblTempTablespace
            // 
            this.lblTempTablespace.AutoSize = true;
            this.lblTempTablespace.Font = new Font("Segoe UI", 10F);
            this.lblTempTablespace.Location = new Point(20, yPos);
            this.lblTempTablespace.Text = "Temporary Tablespace (Optional):";
            yPos += 23;

            // 
            // txtTempTablespace
            // 
            this.txtTempTablespace.Font = new Font("Segoe UI", 10F);
            this.txtTempTablespace.Location = new Point(20, yPos);
            this.txtTempTablespace.Size = new Size(380, 25);
            this.txtTempTablespace.PlaceholderText = "TEMP";
            yPos += 40;

            // 
            // btnCreate
            // 
            this.btnCreate.BackColor = Color.FromArgb(13, 110, 253);
            this.btnCreate.FlatStyle = FlatStyle.Flat;
            this.btnCreate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnCreate.ForeColor = Color.White;
            this.btnCreate.Location = new Point(210, yPos);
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
            this.btnCancel.Location = new Point(315, yPos);
            this.btnCancel.Size = new Size(85, 35);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Click += BtnCancel_Click;

            // Add controls
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblConfirmPassword);
            this.Controls.Add(this.txtConfirmPassword);
            this.Controls.Add(this.lblDefaultTablespace);
            this.Controls.Add(this.txtDefaultTablespace);
            this.Controls.Add(this.lblTempTablespace);
            this.Controls.Add(this.txtTempTablespace);
            this.Controls.Add(this.btnCreate);
            this.Controls.Add(this.btnCancel);

            this.ResumeLayout(false);
            this.PerformLayout();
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
