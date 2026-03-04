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
            this.pnlHeader = new Panel();
            this.lblTitle = new Label();
            this.btnSave = new Button();
            this.btnDrop = new Button();
            this.tabControl = new TabControl();
            this.tabGeneral = new TabPage();
            this.lblCreatedLabel = new Label();
            this.lblCreatedValue = new Label();
            this.lblUsersLabel = new Label();
            this.lblUsersValue = new Label();
            this.lblSysPrivsLabel = new Label();
            this.lblSysPrivsValue = new Label();
            this.lblObjPrivsLabel = new Label();
            this.lblObjPrivsValue = new Label();
            this.chkHasPassword = new CheckBox();
            this.txtPassword = new TextBox();
            this.tabUsers = new TabPage();
            this.dualListBoxUsers = new Components.DualListBox();
            this.tabObjectPrivileges = new TabPage();
            this.privilegePanel = new Components.PrivilegeManagementPanel();
            this.tabSystemPrivileges = new TabPage();
            this.systemPrivilegePanel = new Components.SystemPrivilegePanel();
            
            this.pnlHeader.SuspendLayout();
            this.tabControl.SuspendLayout();
            this.tabGeneral.SuspendLayout();
            this.tabUsers.SuspendLayout();
            this.tabObjectPrivileges.SuspendLayout();
            this.tabSystemPrivileges.SuspendLayout();
            this.SuspendLayout();
            
            // 
            // pnlHeader
            // 
            this.pnlHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.pnlHeader.BackColor = Color.FromArgb(240, 240, 240);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.btnSave);
            this.pnlHeader.Controls.Add(this.btnDrop);
            this.pnlHeader.Location = new Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new Size(1000, 60);
            this.pnlHeader.TabIndex = 0;
            
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.Black;
            this.lblTitle.Location = new Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(150, 30);
            this.lblTitle.Text = "Role Details";
            
            // 
            // btnSave
            // 
            this.btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnSave.BackColor = Color.FromArgb(13, 110, 253);
            this.btnSave.FlatStyle = FlatStyle.Flat;
            this.btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnSave.ForeColor = Color.White;
            this.btnSave.Location = new Point(720, 12);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new Size(120, 35);
            this.btnSave.Text = "Save Changes";
            this.btnSave.Click += new EventHandler(this.BtnSave_Click);
            
            // 
            // btnDrop
            // 
            this.btnDrop.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnDrop.BackColor = Color.FromArgb(220, 53, 69);
            this.btnDrop.FlatStyle = FlatStyle.Flat;
            this.btnDrop.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnDrop.ForeColor = Color.White;
            this.btnDrop.Location = new Point(860, 12);
            this.btnDrop.Name = "btnDrop";
            this.btnDrop.Size = new Size(120, 35);
            this.btnDrop.Text = "Drop Role";
            this.btnDrop.Click += new EventHandler(this.BtnDrop_Click);
            
            // 
            // tabControl
            // 
            this.tabControl.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.tabControl.Controls.Add(this.tabGeneral);
            this.tabControl.Controls.Add(this.tabUsers);
            this.tabControl.Controls.Add(this.tabObjectPrivileges);
            this.tabControl.Controls.Add(this.tabSystemPrivileges);
            this.tabControl.Location = new Point(0, 60);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new Size(1000, 640);
            
            // 
            // tabGeneral
            // 
            this.tabGeneral.AutoScroll = true;
            this.tabGeneral.BackColor = Color.White;
            this.tabGeneral.Controls.Add(this.lblCreatedLabel);
            this.tabGeneral.Controls.Add(this.lblCreatedValue);
            this.tabGeneral.Controls.Add(this.lblUsersLabel);
            this.tabGeneral.Controls.Add(this.lblUsersValue);
            this.tabGeneral.Controls.Add(this.lblSysPrivsLabel);
            this.tabGeneral.Controls.Add(this.lblSysPrivsValue);
            this.tabGeneral.Controls.Add(this.lblObjPrivsLabel);
            this.tabGeneral.Controls.Add(this.lblObjPrivsValue);
            this.tabGeneral.Controls.Add(this.chkHasPassword);
            this.tabGeneral.Controls.Add(this.txtPassword);
            this.tabGeneral.Location = new Point(4, 24);
            this.tabGeneral.Name = "tabGeneral";
            this.tabGeneral.Padding = new Padding(30);
            this.tabGeneral.Size = new Size(992, 612);
            this.tabGeneral.Text = "General";
            
            // 
            // lblCreatedLabel
            // 
            this.lblCreatedLabel.AutoSize = true;
            this.lblCreatedLabel.ForeColor = Color.Gray;
            this.lblCreatedLabel.Location = new Point(30, 30);
            this.lblCreatedLabel.Name = "lblCreatedLabel";
            this.lblCreatedLabel.Size = new Size(60, 15);
            this.lblCreatedLabel.Text = "Created:";
            
            // 
            // lblCreatedValue
            // 
            this.lblCreatedValue.AutoSize = true;
            this.lblCreatedValue.ForeColor = Color.Black;
            this.lblCreatedValue.Location = new Point(250, 30);
            this.lblCreatedValue.Name = "lblCreatedValue";
            this.lblCreatedValue.Size = new Size(100, 15);
            
            // 
            // lblUsersLabel
            // 
            this.lblUsersLabel.AutoSize = true;
            this.lblUsersLabel.ForeColor = Color.Gray;
            this.lblUsersLabel.Location = new Point(30, 60);
            this.lblUsersLabel.Name = "lblUsersLabel";
            this.lblUsersLabel.Size = new Size(100, 15);
            this.lblUsersLabel.Text = "Users Granted:";
            
            // 
            // lblUsersValue
            // 
            this.lblUsersValue.AutoSize = true;
            this.lblUsersValue.ForeColor = Color.Black;
            this.lblUsersValue.Location = new Point(250, 60);
            this.lblUsersValue.Name = "lblUsersValue";
            this.lblUsersValue.Size = new Size(50, 15);
            
            // 
            // lblSysPrivsLabel
            // 
            this.lblSysPrivsLabel.AutoSize = true;
            this.lblSysPrivsLabel.ForeColor = Color.Gray;
            this.lblSysPrivsLabel.Location = new Point(30, 90);
            this.lblSysPrivsLabel.Name = "lblSysPrivsLabel";
            this.lblSysPrivsLabel.Size = new Size(120, 15);
            this.lblSysPrivsLabel.Text = "System Privileges:";
            
            // 
            // lblSysPrivsValue
            // 
            this.lblSysPrivsValue.AutoSize = true;
            this.lblSysPrivsValue.ForeColor = Color.Black;
            this.lblSysPrivsValue.Location = new Point(250, 90);
            this.lblSysPrivsValue.Name = "lblSysPrivsValue";
            this.lblSysPrivsValue.Size = new Size(50, 15);
            
            // 
            // lblObjPrivsLabel
            // 
            this.lblObjPrivsLabel.AutoSize = true;
            this.lblObjPrivsLabel.ForeColor = Color.Gray;
            this.lblObjPrivsLabel.Location = new Point(30, 120);
            this.lblObjPrivsLabel.Name = "lblObjPrivsLabel";
            this.lblObjPrivsLabel.Size = new Size(120, 15);
            this.lblObjPrivsLabel.Text = "Object Privileges:";
            
            // 
            // lblObjPrivsValue
            // 
            this.lblObjPrivsValue.AutoSize = true;
            this.lblObjPrivsValue.ForeColor = Color.Black;
            this.lblObjPrivsValue.Location = new Point(250, 120);
            this.lblObjPrivsValue.Name = "lblObjPrivsValue";
            this.lblObjPrivsValue.Size = new Size(50, 15);
            
            // 
            // chkHasPassword
            // 
            this.chkHasPassword.AutoSize = true;
            this.chkHasPassword.ForeColor = Color.Black;
            this.chkHasPassword.Location = new Point(30, 160);
            this.chkHasPassword.Name = "chkHasPassword";
            this.chkHasPassword.Size = new Size(140, 19);
            this.chkHasPassword.Text = "Password Required";
            this.chkHasPassword.CheckedChanged += new EventHandler(this.ChkHasPassword_CheckedChanged);
            
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = Color.White;
            this.txtPassword.ForeColor = Color.Black;
            this.txtPassword.Location = new Point(250, 158);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '?';
            this.txtPassword.Size = new Size(300, 23);
            this.txtPassword.Visible = false;
            
            // 
            // tabUsers
            // 
            this.tabUsers.BackColor = Color.White;
            this.tabUsers.Controls.Add(this.dualListBoxUsers);
            this.tabUsers.Location = new Point(4, 24);
            this.tabUsers.Name = "tabUsers";
            this.tabUsers.Padding = new Padding(20);
            this.tabUsers.Size = new Size(992, 612);
            this.tabUsers.Text = "Users";
            
            // 
            // dualListBoxUsers
            // 
            this.dualListBoxUsers.Dock = DockStyle.Fill;
            this.dualListBoxUsers.Location = new Point(20, 20);
            this.dualListBoxUsers.Name = "dualListBoxUsers";
            
            // 
            // tabObjectPrivileges
            // 
            this.tabObjectPrivileges.BackColor = Color.White;
            this.tabObjectPrivileges.Controls.Add(this.privilegePanel);
            this.tabObjectPrivileges.Location = new Point(4, 24);
            this.tabObjectPrivileges.Name = "tabObjectPrivileges";
            this.tabObjectPrivileges.Padding = new Padding(20);
            this.tabObjectPrivileges.Size = new Size(992, 612);
            this.tabObjectPrivileges.Text = "Object Privileges";
            
            // 
            // privilegePanel
            // 
            this.privilegePanel.Dock = DockStyle.Fill;
            this.privilegePanel.Location = new Point(20, 20);
            this.privilegePanel.Name = "privilegePanel";
            
            // 
            // tabSystemPrivileges
            // 
            this.tabSystemPrivileges.BackColor = Color.White;
            this.tabSystemPrivileges.Controls.Add(this.systemPrivilegePanel);
            this.tabSystemPrivileges.Location = new Point(4, 24);
            this.tabSystemPrivileges.Name = "tabSystemPrivileges";
            this.tabSystemPrivileges.Padding = new Padding(20);
            this.tabSystemPrivileges.Size = new Size(992, 612);
            this.tabSystemPrivileges.Text = "System Privileges";
            
            // 
            // systemPrivilegePanel
            // 
            this.systemPrivilegePanel.Dock = DockStyle.Fill;
            this.systemPrivilegePanel.Location = new Point(20, 20);
            this.systemPrivilegePanel.Name = "systemPrivilegePanel";
            
            // 
            // RoleDetailForm
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.White;
            this.ClientSize = new Size(1000, 700);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.pnlHeader);
            this.MinimumSize = new Size(900, 600);
            this.Name = "RoleDetailForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Role Details";
            
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.tabControl.ResumeLayout(false);
            this.tabGeneral.ResumeLayout(false);
            this.tabGeneral.PerformLayout();
            this.tabUsers.ResumeLayout(false);
            this.tabObjectPrivileges.ResumeLayout(false);
            this.tabSystemPrivileges.ResumeLayout(false);
            this.ResumeLayout(false);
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
    }
}
