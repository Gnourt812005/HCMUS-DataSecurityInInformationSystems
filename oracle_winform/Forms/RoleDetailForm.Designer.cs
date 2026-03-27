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
            tabCurrentPrivileges = new TabPage();
            currentPrivilegesSummaryPanel = new oracle_winform.Components.CurrentPrivilegesSummaryPanel();
            pnlHeader.SuspendLayout();
            tabControl.SuspendLayout();
            tabGeneral.SuspendLayout();
            tabUsers.SuspendLayout();
            tabObjectPrivileges.SuspendLayout();
            tabSystemPrivileges.SuspendLayout();
            tabCurrentPrivileges.SuspendLayout();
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
            pnlHeader.Margin = new Padding(4, 5, 4, 5);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1429, 100);
            pnlHeader.TabIndex = 0;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(108, 117, 125);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(17, 22);
            btnBack.Margin = new Padding(4, 5, 4, 5);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(93, 58);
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
            lblTitle.Location = new Point(119, 28);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(197, 45);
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
            btnSave.Location = new Point(1029, 20);
            btnSave.Margin = new Padding(4, 5, 4, 5);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(171, 58);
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
            btnDrop.Location = new Point(1229, 20);
            btnDrop.Margin = new Padding(4, 5, 4, 5);
            btnDrop.Name = "btnDrop";
            btnDrop.Size = new Size(171, 58);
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
            tabControl.Controls.Add(tabCurrentPrivileges);
            tabControl.Location = new Point(0, 100);
            tabControl.Margin = new Padding(4, 5, 4, 5);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(1429, 900);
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
            tabGeneral.Location = new Point(4, 34);
            tabGeneral.Margin = new Padding(4, 5, 4, 5);
            tabGeneral.Name = "tabGeneral";
            tabGeneral.Padding = new Padding(43, 50, 43, 50);
            tabGeneral.Size = new Size(1421, 515);
            tabGeneral.TabIndex = 0;
            tabGeneral.Text = "General";
            // 
            // lblCreatedLabel
            // 
            lblCreatedLabel.AutoSize = true;
            lblCreatedLabel.ForeColor = Color.Gray;
            lblCreatedLabel.Location = new Point(43, 50);
            lblCreatedLabel.Margin = new Padding(4, 0, 4, 0);
            lblCreatedLabel.Name = "lblCreatedLabel";
            lblCreatedLabel.Size = new Size(77, 25);
            lblCreatedLabel.TabIndex = 0;
            lblCreatedLabel.Text = "Created:";
            // 
            // lblCreatedValue
            // 
            lblCreatedValue.AutoSize = true;
            lblCreatedValue.ForeColor = Color.Black;
            lblCreatedValue.Location = new Point(357, 50);
            lblCreatedValue.Margin = new Padding(4, 0, 4, 0);
            lblCreatedValue.Name = "lblCreatedValue";
            lblCreatedValue.Size = new Size(0, 25);
            lblCreatedValue.TabIndex = 1;
            // 
            // lblUsersLabel
            // 
            lblUsersLabel.AutoSize = true;
            lblUsersLabel.ForeColor = Color.Gray;
            lblUsersLabel.Location = new Point(43, 100);
            lblUsersLabel.Margin = new Padding(4, 0, 4, 0);
            lblUsersLabel.Name = "lblUsersLabel";
            lblUsersLabel.Size = new Size(127, 25);
            lblUsersLabel.TabIndex = 2;
            lblUsersLabel.Text = "Users Granted:";
            // 
            // lblUsersValue
            // 
            lblUsersValue.AutoSize = true;
            lblUsersValue.ForeColor = Color.Black;
            lblUsersValue.Location = new Point(357, 100);
            lblUsersValue.Margin = new Padding(4, 0, 4, 0);
            lblUsersValue.Name = "lblUsersValue";
            lblUsersValue.Size = new Size(0, 25);
            lblUsersValue.TabIndex = 3;
            // 
            // lblSysPrivsLabel
            // 
            lblSysPrivsLabel.AutoSize = true;
            lblSysPrivsLabel.ForeColor = Color.Gray;
            lblSysPrivsLabel.Location = new Point(43, 150);
            lblSysPrivsLabel.Margin = new Padding(4, 0, 4, 0);
            lblSysPrivsLabel.Name = "lblSysPrivsLabel";
            lblSysPrivsLabel.Size = new Size(152, 25);
            lblSysPrivsLabel.TabIndex = 4;
            lblSysPrivsLabel.Text = "System Privileges:";
            // 
            // lblSysPrivsValue
            // 
            lblSysPrivsValue.AutoSize = true;
            lblSysPrivsValue.ForeColor = Color.Black;
            lblSysPrivsValue.Location = new Point(357, 150);
            lblSysPrivsValue.Margin = new Padding(4, 0, 4, 0);
            lblSysPrivsValue.Name = "lblSysPrivsValue";
            lblSysPrivsValue.Size = new Size(0, 25);
            lblSysPrivsValue.TabIndex = 5;
            // 
            // lblObjPrivsLabel
            // 
            lblObjPrivsLabel.AutoSize = true;
            lblObjPrivsLabel.ForeColor = Color.Gray;
            lblObjPrivsLabel.Location = new Point(43, 200);
            lblObjPrivsLabel.Margin = new Padding(4, 0, 4, 0);
            lblObjPrivsLabel.Name = "lblObjPrivsLabel";
            lblObjPrivsLabel.Size = new Size(147, 25);
            lblObjPrivsLabel.TabIndex = 6;
            lblObjPrivsLabel.Text = "Object Privileges:";
            // 
            // lblObjPrivsValue
            // 
            lblObjPrivsValue.AutoSize = true;
            lblObjPrivsValue.ForeColor = Color.Black;
            lblObjPrivsValue.Location = new Point(357, 200);
            lblObjPrivsValue.Margin = new Padding(4, 0, 4, 0);
            lblObjPrivsValue.Name = "lblObjPrivsValue";
            lblObjPrivsValue.Size = new Size(0, 25);
            lblObjPrivsValue.TabIndex = 7;
            // 
            // chkHasPassword
            // 
            chkHasPassword.AutoSize = true;
            chkHasPassword.ForeColor = Color.Black;
            chkHasPassword.Location = new Point(43, 267);
            chkHasPassword.Margin = new Padding(4, 5, 4, 5);
            chkHasPassword.Name = "chkHasPassword";
            chkHasPassword.Size = new Size(188, 29);
            chkHasPassword.TabIndex = 8;
            chkHasPassword.Text = "Password Required";
            chkHasPassword.CheckedChanged += ChkHasPassword_CheckedChanged;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.White;
            txtPassword.ForeColor = Color.Black;
            txtPassword.Location = new Point(357, 263);
            txtPassword.Margin = new Padding(4, 5, 4, 5);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '?';
            txtPassword.Size = new Size(427, 31);
            txtPassword.TabIndex = 9;
            txtPassword.Visible = false;
            // 
            // tabUsers
            // 
            tabUsers.BackColor = Color.White;
            tabUsers.Controls.Add(dualListBoxUsers);
            tabUsers.Location = new Point(4, 34);
            tabUsers.Margin = new Padding(4, 5, 4, 5);
            tabUsers.Name = "tabUsers";
            tabUsers.Padding = new Padding(29, 33, 29, 33);
            tabUsers.Size = new Size(1421, 1019);
            tabUsers.TabIndex = 1;
            tabUsers.Text = "Users";
            // 
            // dualListBoxUsers
            // 
            dualListBoxUsers.Dock = DockStyle.Fill;
            dualListBoxUsers.Location = new Point(29, 33);
            dualListBoxUsers.Margin = new Padding(6, 8, 6, 8);
            dualListBoxUsers.Name = "dualListBoxUsers";
            dualListBoxUsers.Size = new Size(1363, 953);
            dualListBoxUsers.TabIndex = 0;
            // 
            // tabObjectPrivileges
            // 
            tabObjectPrivileges.AutoScroll = true;
            tabObjectPrivileges.BackColor = Color.White;
            tabObjectPrivileges.Controls.Add(privilegePanel);
            tabObjectPrivileges.Location = new Point(4, 34);
            tabObjectPrivileges.Margin = new Padding(4, 5, 4, 5);
            tabObjectPrivileges.Name = "tabObjectPrivileges";
            tabObjectPrivileges.Padding = new Padding(29, 33, 29, 33);
            tabObjectPrivileges.Size = new Size(1421, 862);
            tabObjectPrivileges.TabIndex = 2;
            tabObjectPrivileges.Text = "Object Privileges";
            // 
            // privilegePanel
            // 
            privilegePanel.AutoSize = true;
            privilegePanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            privilegePanel.Location = new Point(29, 33);
            privilegePanel.Margin = new Padding(6, 8, 6, 8);
            privilegePanel.Name = "privilegePanel";
            privilegePanel.Size = new Size(1218, 920);
            privilegePanel.TabIndex = 0;
            // 
            // tabSystemPrivileges
            // 
            tabSystemPrivileges.BackColor = Color.White;
            tabSystemPrivileges.Controls.Add(systemPrivilegePanel);
            tabSystemPrivileges.Location = new Point(4, 34);
            tabSystemPrivileges.Margin = new Padding(4, 5, 4, 5);
            tabSystemPrivileges.Name = "tabSystemPrivileges";
            tabSystemPrivileges.Padding = new Padding(29, 33, 29, 33);
            tabSystemPrivileges.Size = new Size(1421, 515);
            tabSystemPrivileges.TabIndex = 3;
            tabSystemPrivileges.Text = "System Privileges";
            // 
            // systemPrivilegePanel
            // 
            systemPrivilegePanel.Dock = DockStyle.Fill;
            systemPrivilegePanel.Location = new Point(29, 33);
            systemPrivilegePanel.Margin = new Padding(6, 8, 6, 8);
            systemPrivilegePanel.Name = "systemPrivilegePanel";
            systemPrivilegePanel.Size = new Size(1363, 449);
            systemPrivilegePanel.TabIndex = 0;
            // 
            // tabCurrentPrivileges
            // 
            tabCurrentPrivileges.BackColor = Color.White;
            tabCurrentPrivileges.Controls.Add(currentPrivilegesSummaryPanel);
            tabCurrentPrivileges.Location = new Point(4, 34);
            tabCurrentPrivileges.Margin = new Padding(4, 5, 4, 5);
            tabCurrentPrivileges.Name = "tabCurrentPrivileges";
            tabCurrentPrivileges.Padding = new Padding(29, 33, 29, 33);
            tabCurrentPrivileges.Size = new Size(1421, 515);
            tabCurrentPrivileges.TabIndex = 4;
            tabCurrentPrivileges.Text = "Current Privileges";
            // 
            // currentPrivilegesSummaryPanel
            // 
            currentPrivilegesSummaryPanel.AutoSize = true;
            currentPrivilegesSummaryPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            currentPrivilegesSummaryPanel.Dock = DockStyle.Fill;
            currentPrivilegesSummaryPanel.Location = new Point(29, 33);
            currentPrivilegesSummaryPanel.Margin = new Padding(6, 8, 6, 8);
            currentPrivilegesSummaryPanel.Name = "currentPrivilegesSummaryPanel";
            currentPrivilegesSummaryPanel.Size = new Size(1363, 449);
            currentPrivilegesSummaryPanel.TabIndex = 0;
            // 
            // RoleDetailForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1429, 1050);
            Controls.Add(tabControl);
            Controls.Add(pnlHeader);
            Margin = new Padding(4, 5, 4, 5);
            MinimumSize = new Size(1276, 963);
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
            tabObjectPrivileges.PerformLayout();
            tabSystemPrivileges.ResumeLayout(false);
            tabCurrentPrivileges.ResumeLayout(false);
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
        private TabPage tabCurrentPrivileges;
        private Components.CurrentPrivilegesSummaryPanel currentPrivilegesSummaryPanel;
        private Button btnBack;
    }
}