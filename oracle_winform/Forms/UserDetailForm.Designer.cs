namespace oracle_winform.Forms
{
    partial class UserDetailForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            btnBack = new Button();
            lblTitle = new Label();
            btnSave = new Button();
            btnDrop = new Button();
            tabControl = new TabControl();
            tabGeneral = new TabPage();
            lblCreatedLabel = new Label();
            lblCreatedValue = new Label();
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
            tabRoles = new TabPage();
            tabObjectPrivileges = new TabPage();
            tabSystemPrivileges = new TabPage();
            tabCurrentPrivileges = new TabPage();
            pnlHeader.SuspendLayout();
            tabControl.SuspendLayout();
            tabGeneral.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlHeader.BackColor = Color.FromArgb(240, 240, 240);
            pnlHeader.Controls.Add(btnBack);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(btnSave);
            pnlHeader.Controls.Add(btnDrop);
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(3, 4, 3, 4);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1143, 80);
            pnlHeader.TabIndex = 0;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(108, 117, 125);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(14, 18);
            btnBack.Margin = new Padding(3, 4, 3, 4);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(74, 46);
            btnBack.TabIndex = 9;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.Black;
            lblTitle.Location = new Point(95, 22);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(171, 37);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "User Details";
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSave.BackColor = Color.FromArgb(13, 110, 253);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(823, 16);
            btnSave.Margin = new Padding(3, 4, 3, 4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(137, 46);
            btnSave.TabIndex = 1;
            btnSave.Text = "Save Changes";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += BtnSave_Click;
            // 
            // btnDrop
            // 
            btnDrop.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDrop.BackColor = Color.FromArgb(220, 53, 69);
            btnDrop.FlatStyle = FlatStyle.Flat;
            btnDrop.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDrop.ForeColor = Color.White;
            btnDrop.Location = new Point(983, 16);
            btnDrop.Margin = new Padding(3, 4, 3, 4);
            btnDrop.Name = "btnDrop";
            btnDrop.Size = new Size(137, 46);
            btnDrop.TabIndex = 2;
            btnDrop.Text = "Drop User";
            btnDrop.UseVisualStyleBackColor = false;
            btnDrop.Click += BtnDrop_Click;
            // 
            // tabControl
            // 
            tabControl.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabControl.Controls.Add(tabGeneral);
            tabControl.Controls.Add(tabRoles);
            tabControl.Controls.Add(tabObjectPrivileges);
            tabControl.Controls.Add(tabSystemPrivileges);
            tabControl.Controls.Add(tabCurrentPrivileges);
            tabControl.Location = new Point(0, 80);
            tabControl.Margin = new Padding(3, 4, 3, 4);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(1143, 720);
            tabControl.TabIndex = 0;
            // 
            // tabGeneral
            // 
            tabGeneral.AutoScroll = true;
            tabGeneral.BackColor = Color.White;
            tabGeneral.Controls.Add(lblCreatedLabel);
            tabGeneral.Controls.Add(lblCreatedValue);
            tabGeneral.Controls.Add(lblUsername);
            tabGeneral.Controls.Add(txtUsername);
            tabGeneral.Controls.Add(lblPassword);
            tabGeneral.Controls.Add(txtPassword);
            tabGeneral.Controls.Add(lblConfirmPassword);
            tabGeneral.Controls.Add(txtConfirmPassword);
            tabGeneral.Controls.Add(lblDefaultTablespace);
            tabGeneral.Controls.Add(cboDefaultTablespace);
            tabGeneral.Controls.Add(lblTempTablespace);
            tabGeneral.Controls.Add(cboTempTablespace);
            tabGeneral.Location = new Point(4, 29);
            tabGeneral.Margin = new Padding(3, 4, 3, 4);
            tabGeneral.Name = "tabGeneral";
            tabGeneral.Padding = new Padding(34, 40, 34, 40);
            tabGeneral.Size = new Size(1135, 687);
            tabGeneral.TabIndex = 0;
            tabGeneral.Text = "General";
            // 
            // lblCreatedLabel
            // 
            lblCreatedLabel.AutoSize = true;
            lblCreatedLabel.ForeColor = Color.Gray;
            lblCreatedLabel.Location = new Point(43, 50);
            lblCreatedLabel.Margin = new Padding(2, 0, 2, 0);
            lblCreatedLabel.Name = "lblCreatedLabel";
            lblCreatedLabel.Size = new Size(64, 20);
            lblCreatedLabel.TabIndex = 0;
            lblCreatedLabel.Text = "Created:";
            // 
            // lblCreatedValue
            // 
            lblCreatedValue.AutoSize = true;
            lblCreatedValue.ForeColor = Color.Black;
            lblCreatedValue.Location = new Point(286, 50);
            lblCreatedValue.Margin = new Padding(2, 0, 2, 0);
            lblCreatedValue.Name = "lblCreatedValue";
            lblCreatedValue.Size = new Size(0, 20);
            lblCreatedValue.TabIndex = 1;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 10F);
            lblUsername.Location = new Point(43, 90);
            lblUsername.Margin = new Padding(2, 0, 2, 0);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(91, 23);
            lblUsername.TabIndex = 2;
            lblUsername.Text = "Username:";
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.FromArgb(240, 240, 240);
            txtUsername.Enabled = false;
            txtUsername.Font = new Font("Segoe UI", 10F);
            txtUsername.Location = new Point(286, 87);
            txtUsername.Margin = new Padding(2, 2, 2, 2);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(380, 30);
            txtUsername.TabIndex = 3;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 10F);
            lblPassword.Location = new Point(43, 130);
            lblPassword.Margin = new Padding(2, 0, 2, 0);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(84, 23);
            lblPassword.TabIndex = 4;
            lblPassword.Text = "Password:";
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 10F);
            txtPassword.Location = new Point(286, 127);
            txtPassword.Margin = new Padding(2, 2, 2, 2);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '●';
            txtPassword.PlaceholderText = "Leave empty to keep current password";
            txtPassword.Size = new Size(380, 30);
            txtPassword.TabIndex = 5;
            // 
            // lblConfirmPassword
            // 
            lblConfirmPassword.AutoSize = true;
            lblConfirmPassword.Font = new Font("Segoe UI", 10F);
            lblConfirmPassword.Location = new Point(43, 170);
            lblConfirmPassword.Margin = new Padding(2, 0, 2, 0);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.Size = new Size(150, 23);
            lblConfirmPassword.TabIndex = 6;
            lblConfirmPassword.Text = "Confirm Password:";
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Font = new Font("Segoe UI", 10F);
            txtConfirmPassword.Location = new Point(286, 167);
            txtConfirmPassword.Margin = new Padding(2, 2, 2, 2);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.PasswordChar = '●';
            txtConfirmPassword.Size = new Size(380, 30);
            txtConfirmPassword.TabIndex = 7;
            // 
            // lblDefaultTablespace
            // 
            lblDefaultTablespace.AutoSize = true;
            lblDefaultTablespace.Font = new Font("Segoe UI", 10F);
            lblDefaultTablespace.Location = new Point(43, 210);
            lblDefaultTablespace.Margin = new Padding(2, 0, 2, 0);
            lblDefaultTablespace.Name = "lblDefaultTablespace";
            lblDefaultTablespace.Size = new Size(156, 23);
            lblDefaultTablespace.TabIndex = 8;
            lblDefaultTablespace.Text = "Default Tablespace:";
            // 
            // cboDefaultTablespace
            // 
            cboDefaultTablespace.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDefaultTablespace.Font = new Font("Segoe UI", 10F);
            cboDefaultTablespace.FormattingEnabled = true;
            cboDefaultTablespace.Location = new Point(286, 207);
            cboDefaultTablespace.Margin = new Padding(2, 2, 2, 2);
            cboDefaultTablespace.Name = "cboDefaultTablespace";
            cboDefaultTablespace.Size = new Size(380, 31);
            cboDefaultTablespace.TabIndex = 9;
            // 
            // lblTempTablespace
            // 
            lblTempTablespace.AutoSize = true;
            lblTempTablespace.Font = new Font("Segoe UI", 10F);
            lblTempTablespace.Location = new Point(43, 250);
            lblTempTablespace.Margin = new Padding(2, 0, 2, 0);
            lblTempTablespace.Name = "lblTempTablespace";
            lblTempTablespace.Size = new Size(181, 23);
            lblTempTablespace.TabIndex = 10;
            lblTempTablespace.Text = "Temporary Tablespace:";
            // 
            // cboTempTablespace
            // 
            cboTempTablespace.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTempTablespace.Font = new Font("Segoe UI", 10F);
            cboTempTablespace.FormattingEnabled = true;
            cboTempTablespace.Location = new Point(286, 247);
            cboTempTablespace.Margin = new Padding(2, 2, 2, 2);
            cboTempTablespace.Name = "cboTempTablespace";
            cboTempTablespace.Size = new Size(380, 31);
            cboTempTablespace.TabIndex = 11;
            // 
            // tabRoles
            // 
            tabRoles.BackColor = Color.White;
            tabRoles.Location = new Point(4, 29);
            tabRoles.Margin = new Padding(3, 4, 3, 4);
            tabRoles.Name = "tabRoles";
            tabRoles.Padding = new Padding(23, 26, 23, 26);
            tabRoles.Size = new Size(1135, 687);
            tabRoles.TabIndex = 1;
            tabRoles.Text = "Roles";
            // 
            // tabObjectPrivileges
            // 
            tabObjectPrivileges.AutoScroll = true;
            tabObjectPrivileges.BackColor = Color.White;
            tabObjectPrivileges.Location = new Point(4, 29);
            tabObjectPrivileges.Margin = new Padding(3, 4, 3, 4);
            tabObjectPrivileges.Name = "tabObjectPrivileges";
            tabObjectPrivileges.Padding = new Padding(23, 26, 23, 26);
            tabObjectPrivileges.Size = new Size(1135, 687);
            tabObjectPrivileges.TabIndex = 2;
            tabObjectPrivileges.Text = "Object Privileges";
            // 
            // tabSystemPrivileges
            // 
            tabSystemPrivileges.BackColor = Color.White;
            tabSystemPrivileges.Location = new Point(4, 29);
            tabSystemPrivileges.Margin = new Padding(3, 4, 3, 4);
            tabSystemPrivileges.Name = "tabSystemPrivileges";
            tabSystemPrivileges.Padding = new Padding(23, 26, 23, 26);
            tabSystemPrivileges.Size = new Size(1135, 687);
            tabSystemPrivileges.TabIndex = 3;
            tabSystemPrivileges.Text = "System Privileges";
            // 
            // tabCurrentPrivileges
            // 
            tabCurrentPrivileges.BackColor = Color.White;
            tabCurrentPrivileges.Location = new Point(4, 29);
            tabCurrentPrivileges.Margin = new Padding(3, 4, 3, 4);
            tabCurrentPrivileges.Name = "tabCurrentPrivileges";
            tabCurrentPrivileges.Padding = new Padding(23, 26, 23, 26);
            tabCurrentPrivileges.Size = new Size(1135, 687);
            tabCurrentPrivileges.TabIndex = 4;
            tabCurrentPrivileges.Text = "Current Privileges";
            // 
            // UserDetailForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1143, 840);
            Controls.Add(tabControl);
            Controls.Add(pnlHeader);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1024, 780);
            Name = "UserDetailForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "User Details";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            tabControl.ResumeLayout(false);
            tabGeneral.ResumeLayout(false);
            tabGeneral.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Button btnSave;
        private Button btnDrop;
        private Button btnBack;
        private TabControl tabControl;
        private TabPage tabGeneral;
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
        private Label lblCreatedLabel;
        private Label lblCreatedValue;
        private TabPage tabRoles;
        private TabPage tabObjectPrivileges;
        private TabPage tabSystemPrivileges;
        private TabPage tabCurrentPrivileges;
    }
}