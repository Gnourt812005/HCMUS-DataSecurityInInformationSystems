namespace oracle_winform.Forms
{
    partial class RoleDetailForm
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
            lblUsersLabel = new Label();
            lblUsersValue = new Label();
            lblSysPrivsLabel = new Label();
            lblSysPrivsValue = new Label();
            lblObjPrivsLabel = new Label();
            lblObjPrivsValue = new Label();
            chkHasPassword = new CheckBox();
            txtPassword = new TextBox();
            tabUsers = new TabPage();
            dualListBoxUsers = new oracle_winform.Components.DualListBox();
            tabObjectPrivileges = new TabPage();
            privilegePanel = new oracle_winform.Components.PrivilegeManagementPanel();
            tabSystemPrivileges = new TabPage();
            systemPrivilegePanel = new oracle_winform.Components.SystemPrivilegePanel();
            pnlHeader.SuspendLayout();
            tabControl.SuspendLayout();
            tabGeneral.SuspendLayout();
            tabUsers.SuspendLayout();
            tabObjectPrivileges.SuspendLayout();
            tabSystemPrivileges.SuspendLayout();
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
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1000, 60);
            pnlHeader.TabIndex = 0;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(108, 117, 125);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(12, 13);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(65, 35);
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
            lblTitle.Location = new Point(83, 17);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(134, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Role Details";
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSave.BackColor = Color.FromArgb(13, 110, 253);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(720, 12);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(120, 35);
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
            btnDrop.Location = new Point(860, 12);
            btnDrop.Name = "btnDrop";
            btnDrop.Size = new Size(120, 35);
            btnDrop.TabIndex = 2;
            btnDrop.Text = "Drop Role";
            btnDrop.UseVisualStyleBackColor = false;
            btnDrop.Click += BtnDrop_Click;
            // 
            // tabControl
            // 
            tabControl.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabControl.Controls.Add(tabGeneral);
            tabControl.Controls.Add(tabUsers);
            tabControl.Controls.Add(tabObjectPrivileges);
            tabControl.Controls.Add(tabSystemPrivileges);
            tabControl.Location = new Point(0, 60);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(1000, 640);
            tabControl.TabIndex = 0;
            // 
            // tabGeneral
            // 
            tabGeneral.AutoScroll = true;
            tabGeneral.BackColor = Color.White;
            tabGeneral.Controls.Add(lblCreatedLabel);
            tabGeneral.Controls.Add(lblCreatedValue);
            tabGeneral.Controls.Add(lblUsersLabel);
            tabGeneral.Controls.Add(lblUsersValue);
            tabGeneral.Controls.Add(lblSysPrivsLabel);
            tabGeneral.Controls.Add(lblSysPrivsValue);
            tabGeneral.Controls.Add(lblObjPrivsLabel);
            tabGeneral.Controls.Add(lblObjPrivsValue);
            tabGeneral.Controls.Add(chkHasPassword);
            tabGeneral.Controls.Add(txtPassword);
            tabGeneral.Location = new Point(4, 24);
            tabGeneral.Name = "tabGeneral";
            tabGeneral.Padding = new Padding(30);
            tabGeneral.Size = new Size(992, 612);
            tabGeneral.TabIndex = 0;
            tabGeneral.Text = "General";
            // 
            // lblCreatedLabel
            // 
            lblCreatedLabel.AutoSize = true;
            lblCreatedLabel.ForeColor = Color.Gray;
            lblCreatedLabel.Location = new Point(30, 30);
            lblCreatedLabel.Name = "lblCreatedLabel";
            lblCreatedLabel.Size = new Size(51, 15);
            lblCreatedLabel.TabIndex = 0;
            lblCreatedLabel.Text = "Created:";
            // 
            // lblCreatedValue
            // 
            lblCreatedValue.AutoSize = true;
            lblCreatedValue.ForeColor = Color.Black;
            lblCreatedValue.Location = new Point(250, 30);
            lblCreatedValue.Name = "lblCreatedValue";
            lblCreatedValue.Size = new Size(0, 15);
            lblCreatedValue.TabIndex = 1;
            // 
            // lblUsersLabel
            // 
            lblUsersLabel.AutoSize = true;
            lblUsersLabel.ForeColor = Color.Gray;
            lblUsersLabel.Location = new Point(30, 60);
            lblUsersLabel.Name = "lblUsersLabel";
            lblUsersLabel.Size = new Size(83, 15);
            lblUsersLabel.TabIndex = 2;
            lblUsersLabel.Text = "Users Granted:";
            // 
            // lblUsersValue
            // 
            lblUsersValue.AutoSize = true;
            lblUsersValue.ForeColor = Color.Black;
            lblUsersValue.Location = new Point(250, 60);
            lblUsersValue.Name = "lblUsersValue";
            lblUsersValue.Size = new Size(0, 15);
            lblUsersValue.TabIndex = 3;
            // 
            // lblSysPrivsLabel
            // 
            lblSysPrivsLabel.AutoSize = true;
            lblSysPrivsLabel.ForeColor = Color.Gray;
            lblSysPrivsLabel.Location = new Point(30, 90);
            lblSysPrivsLabel.Name = "lblSysPrivsLabel";
            lblSysPrivsLabel.Size = new Size(101, 15);
            lblSysPrivsLabel.TabIndex = 4;
            lblSysPrivsLabel.Text = "System Privileges:";
            // 
            // lblSysPrivsValue
            // 
            lblSysPrivsValue.AutoSize = true;
            lblSysPrivsValue.ForeColor = Color.Black;
            lblSysPrivsValue.Location = new Point(250, 90);
            lblSysPrivsValue.Name = "lblSysPrivsValue";
            lblSysPrivsValue.Size = new Size(0, 15);
            lblSysPrivsValue.TabIndex = 5;
            // 
            // lblObjPrivsLabel
            // 
            lblObjPrivsLabel.AutoSize = true;
            lblObjPrivsLabel.ForeColor = Color.Gray;
            lblObjPrivsLabel.Location = new Point(30, 120);
            lblObjPrivsLabel.Name = "lblObjPrivsLabel";
            lblObjPrivsLabel.Size = new Size(98, 15);
            lblObjPrivsLabel.TabIndex = 6;
            lblObjPrivsLabel.Text = "Object Privileges:";
            // 
            // lblObjPrivsValue
            // 
            lblObjPrivsValue.AutoSize = true;
            lblObjPrivsValue.ForeColor = Color.Black;
            lblObjPrivsValue.Location = new Point(250, 120);
            lblObjPrivsValue.Name = "lblObjPrivsValue";
            lblObjPrivsValue.Size = new Size(0, 15);
            lblObjPrivsValue.TabIndex = 7;
            // 
            // chkHasPassword
            // 
            chkHasPassword.AutoSize = true;
            chkHasPassword.ForeColor = Color.Black;
            chkHasPassword.Location = new Point(30, 160);
            chkHasPassword.Name = "chkHasPassword";
            chkHasPassword.Size = new Size(126, 19);
            chkHasPassword.TabIndex = 8;
            chkHasPassword.Text = "Password Required";
            chkHasPassword.CheckedChanged += ChkHasPassword_CheckedChanged;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.White;
            txtPassword.ForeColor = Color.Black;
            txtPassword.Location = new Point(250, 158);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '?';
            txtPassword.Size = new Size(300, 23);
            txtPassword.TabIndex = 9;
            txtPassword.Visible = false;
            // 
            // tabUsers
            // 
            tabUsers.BackColor = Color.White;
            tabUsers.Controls.Add(dualListBoxUsers);
            tabUsers.Location = new Point(4, 24);
            tabUsers.Name = "tabUsers";
            tabUsers.Padding = new Padding(20);
            tabUsers.Size = new Size(192, 72);
            tabUsers.TabIndex = 1;
            tabUsers.Text = "Users";
            // 
            // dualListBoxUsers
            // 
            dualListBoxUsers.Dock = DockStyle.Fill;
            dualListBoxUsers.Location = new Point(20, 20);
            dualListBoxUsers.Name = "dualListBoxUsers";
            dualListBoxUsers.Size = new Size(152, 32);
            dualListBoxUsers.TabIndex = 0;
            // 
            // tabObjectPrivileges
            // 
            tabObjectPrivileges.BackColor = Color.White;
            tabObjectPrivileges.Controls.Add(privilegePanel);
            tabObjectPrivileges.Location = new Point(4, 24);
            tabObjectPrivileges.Name = "tabObjectPrivileges";
            tabObjectPrivileges.Padding = new Padding(20);
            tabObjectPrivileges.Size = new Size(992, 612);
            tabObjectPrivileges.TabIndex = 2;
            tabObjectPrivileges.Text = "Object Privileges";
            // 
            // privilegePanel
            // 
            privilegePanel.Dock = DockStyle.Fill;
            privilegePanel.Location = new Point(20, 20);
            privilegePanel.Name = "privilegePanel";
            privilegePanel.Size = new Size(952, 572);
            privilegePanel.TabIndex = 0;
            // 
            // tabSystemPrivileges
            // 
            tabSystemPrivileges.BackColor = Color.White;
            tabSystemPrivileges.Controls.Add(systemPrivilegePanel);
            tabSystemPrivileges.Location = new Point(4, 24);
            tabSystemPrivileges.Name = "tabSystemPrivileges";
            tabSystemPrivileges.Padding = new Padding(20);
            tabSystemPrivileges.Size = new Size(192, 72);
            tabSystemPrivileges.TabIndex = 3;
            tabSystemPrivileges.Text = "System Privileges";
            // 
            // systemPrivilegePanel
            // 
            systemPrivilegePanel.Dock = DockStyle.Fill;
            systemPrivilegePanel.Location = new Point(20, 20);
            systemPrivilegePanel.Name = "systemPrivilegePanel";
            systemPrivilegePanel.Size = new Size(152, 32);
            systemPrivilegePanel.TabIndex = 0;
            // 
            // RoleDetailForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1000, 700);
            Controls.Add(tabControl);
            Controls.Add(pnlHeader);
            MinimumSize = new Size(900, 600);
            Name = "RoleDetailForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Role Details";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            tabControl.ResumeLayout(false);
            tabGeneral.ResumeLayout(false);
            tabGeneral.PerformLayout();
            tabUsers.ResumeLayout(false);
            tabObjectPrivileges.ResumeLayout(false);
            tabSystemPrivileges.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Button btnSave;
        private Button btnDrop;
        private TabControl tabControl;
        private TabPage tabGeneral;
        private Label lblCreatedLabel;
        private Label lblCreatedValue;
        private Label lblUsersLabel;
        private Label lblUsersValue;
        private Label lblSysPrivsLabel;
        private Label lblSysPrivsValue;
        private Label lblObjPrivsLabel;
        private Label lblObjPrivsValue;
        private CheckBox chkHasPassword;
        private TextBox txtPassword;
        private TabPage tabUsers;
        private Components.DualListBox dualListBoxUsers;
        private TabPage tabObjectPrivileges;
        private Components.PrivilegeManagementPanel privilegePanel;
        private TabPage tabSystemPrivileges;
        private Components.SystemPrivilegePanel systemPrivilegePanel;
        private Button btnBack;
    }
}
