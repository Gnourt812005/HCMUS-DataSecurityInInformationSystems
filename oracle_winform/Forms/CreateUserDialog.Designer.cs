namespace oracle_winform.Forms
{
    partial class CreateUserDialog
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblConfirmPassword = new Label();
            txtConfirmPassword = new TextBox();
            lblDefaultTablespace = new Label();
            cboDefaultTablespace = new ComboBox();
            lblTempTablespace = new Label();
            cboTempTablespace = new ComboBox();
            btnCreate = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(33, 37, 41);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(380, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Create New User";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 10F);
            lblUsername.Location = new Point(20, 65);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(75, 19);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "Username:";
            // 
            // txtUsername
            // 
            txtUsername.CharacterCasing = CharacterCasing.Upper;
            txtUsername.Font = new Font("Segoe UI", 10F);
            txtUsername.Location = new Point(20, 88);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(380, 25);
            txtUsername.TabIndex = 2;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 10F);
            lblPassword.Location = new Point(20, 128);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(73, 19);
            lblPassword.TabIndex = 3;
            lblPassword.Text = "Password:";
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 10F);
            txtPassword.Location = new Point(20, 151);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '●';
            txtPassword.Size = new Size(380, 25);
            txtPassword.TabIndex = 4;
            // 
            // lblConfirmPassword
            // 
            lblConfirmPassword.AutoSize = true;
            lblConfirmPassword.Font = new Font("Segoe UI", 10F);
            lblConfirmPassword.Location = new Point(20, 191);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.Size = new Size(133, 19);
            lblConfirmPassword.TabIndex = 5;
            lblConfirmPassword.Text = "Confirm Password:";
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Font = new Font("Segoe UI", 10F);
            txtConfirmPassword.Location = new Point(20, 214);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.PasswordChar = '●';
            txtConfirmPassword.Size = new Size(380, 25);
            txtConfirmPassword.TabIndex = 6;
            // 
            // lblDefaultTablespace
            // 
            lblDefaultTablespace.AutoSize = true;
            lblDefaultTablespace.Font = new Font("Segoe UI", 10F);
            lblDefaultTablespace.Location = new Point(20, 254);
            lblDefaultTablespace.Name = "lblDefaultTablespace";
            lblDefaultTablespace.Size = new Size(195, 19);
            lblDefaultTablespace.TabIndex = 7;
            lblDefaultTablespace.Text = "Default Tablespace (Optional):";
            // 
            // cboDefaultTablespace
            // 
            cboDefaultTablespace.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDefaultTablespace.Font = new Font("Segoe UI", 10F);
            cboDefaultTablespace.FormattingEnabled = true;
            cboDefaultTablespace.Location = new Point(20, 277);
            cboDefaultTablespace.Name = "cboDefaultTablespace";
            cboDefaultTablespace.Size = new Size(380, 25);
            cboDefaultTablespace.TabIndex = 8;
            // 
            // lblTempTablespace
            // 
            lblTempTablespace.AutoSize = true;
            lblTempTablespace.Font = new Font("Segoe UI", 10F);
            lblTempTablespace.Location = new Point(20, 317);
            lblTempTablespace.Name = "lblTempTablespace";
            lblTempTablespace.Size = new Size(223, 19);
            lblTempTablespace.TabIndex = 9;
            lblTempTablespace.Text = "Temporary Tablespace (Optional):";
            // 
            // cboTempTablespace
            // 
            cboTempTablespace.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTempTablespace.Font = new Font("Segoe UI", 10F);
            cboTempTablespace.FormattingEnabled = true;
            cboTempTablespace.Location = new Point(20, 340);
            cboTempTablespace.Name = "cboTempTablespace";
            cboTempTablespace.Size = new Size(380, 25);
            cboTempTablespace.TabIndex = 10;
            // 
            // btnCreate
            // 
            btnCreate.BackColor = Color.FromArgb(13, 110, 253);
            btnCreate.FlatAppearance.BorderSize = 0;
            btnCreate.FlatStyle = FlatStyle.Flat;
            btnCreate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCreate.ForeColor = Color.White;
            btnCreate.Location = new Point(210, 385);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(95, 35);
            btnCreate.TabIndex = 11;
            btnCreate.Text = "Create";
            btnCreate.UseVisualStyleBackColor = false;
            btnCreate.Click += BtnCreate_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(108, 117, 125);
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(315, 385);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(85, 35);
            btnCancel.TabIndex = 12;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += BtnCancel_Click;
            // 
            // CreateUserDialog
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(420, 440);
            Controls.Add(btnCancel);
            Controls.Add(btnCreate);
            Controls.Add(cboTempTablespace);
            Controls.Add(lblTempTablespace);
            Controls.Add(cboDefaultTablespace);
            Controls.Add(lblDefaultTablespace);
            Controls.Add(txtConfirmPassword);
            Controls.Add(lblConfirmPassword);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(txtUsername);
            Controls.Add(lblUsername);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CreateUserDialog";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Create New User";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblConfirmPassword;
        private TextBox txtConfirmPassword;
        private Label lblDefaultTablespace;
        private ComboBox cboDefaultTablespace;
        private Label lblTempTablespace;
        private ComboBox cboTempTablespace;
        private Button btnCreate;
        private Button btnCancel;
    }
}