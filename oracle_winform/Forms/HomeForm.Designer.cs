namespace oracle_winform.Forms
{
    partial class HomeForm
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
            pnlHeader = new Panel();
            lblTitle = new Label();
            lblUser = new Label();
            btnLogout = new Button();
            pnlDashboard = new FlowLayoutPanel();
            cardRoles = new Panel();
            lblRolesDesc = new Label();
            lblRolesTitle = new Label();
            lblRolesIcon = new Label();
            cardUsers = new Panel();
            lblUsersDesc = new Label();
            lblUsersTitle = new Label();
            lblUsersIcon = new Label();
            cardHospitalUser = new Panel();
            lblHospitalUserDesc = new Label();
            lblHospitalUserTitle = new Label();
            lblHospitalUserIcon = new Label();
            cardAudit = new Panel();
            lblAuditDesc = new Label();
            lblAuditTitle = new Label();
            lblAuditIcon = new Label();
            pnlHeader.SuspendLayout();
            pnlDashboard.SuspendLayout();
            cardRoles.SuspendLayout();
            cardUsers.SuspendLayout();
            cardHospitalUser.SuspendLayout();
            cardAudit.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlHeader.BackColor = Color.FromArgb(0, 102, 204);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblUser);
            pnlHeader.Controls.Add(btnLogout);
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1011, 80);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(416, 37);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Oracle Access Control Manager";
            // 
            // lblUser
            // 
            lblUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Segoe UI", 11F);
            lblUser.ForeColor = Color.White;
            lblUser.Location = new Point(787, 27);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(69, 20);
            lblUser.TabIndex = 1;
            lblUser.Text = "User: SYS";
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLogout.BackColor = Color.FromArgb(220, 53, 69);
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(887, 22);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(100, 35);
            btnLogout.TabIndex = 2;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += BtnLogout_Click;
            // 
            // pnlDashboard
            // 
            pnlDashboard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlDashboard.AutoScroll = true;
            pnlDashboard.BackColor = Color.FromArgb(240, 242, 245);
            pnlDashboard.Controls.Add(cardRoles);
            pnlDashboard.Controls.Add(cardUsers);
            pnlDashboard.Controls.Add(cardHospitalUser);
            pnlDashboard.Controls.Add(cardAudit);
            pnlDashboard.Location = new Point(0, 80);
            pnlDashboard.Name = "pnlDashboard";
            pnlDashboard.Padding = new Padding(50);
            pnlDashboard.Size = new Size(1011, 720);
            pnlDashboard.TabIndex = 1;
            // 
            // cardRoles
            // 
            cardRoles.BackColor = Color.White;
            cardRoles.BorderStyle = BorderStyle.FixedSingle;
            cardRoles.Controls.Add(lblRolesDesc);
            cardRoles.Controls.Add(lblRolesTitle);
            cardRoles.Controls.Add(lblRolesIcon);
            cardRoles.Cursor = Cursors.Hand;
            cardRoles.Location = new Point(53, 53);
            cardRoles.Margin = new Padding(3, 3, 20, 3);
            cardRoles.Name = "cardRoles";
            cardRoles.Size = new Size(280, 280);
            cardRoles.TabIndex = 0;
            cardRoles.Click += CardRoles_Click;
            cardRoles.MouseEnter += Card_MouseEnter;
            cardRoles.MouseLeave += Card_MouseLeave;
            // 
            // lblRolesDesc
            // 
            lblRolesDesc.Cursor = Cursors.Hand;
            lblRolesDesc.Font = new Font("Segoe UI", 11F);
            lblRolesDesc.ForeColor = Color.FromArgb(108, 117, 125);
            lblRolesDesc.Location = new Point(20, 170);
            lblRolesDesc.Name = "lblRolesDesc";
            lblRolesDesc.Size = new Size(240, 80);
            lblRolesDesc.TabIndex = 2;
            lblRolesDesc.Text = "Manage database roles\r\nGrant & revoke privileges\r\nAssign users to roles";
            lblRolesDesc.TextAlign = ContentAlignment.TopCenter;
            lblRolesDesc.Click += CardRoles_Click;
            // 
            // lblRolesTitle
            // 
            lblRolesTitle.Cursor = Cursors.Hand;
            lblRolesTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblRolesTitle.ForeColor = Color.FromArgb(33, 37, 41);
            lblRolesTitle.Location = new Point(20, 130);
            lblRolesTitle.Name = "lblRolesTitle";
            lblRolesTitle.Size = new Size(240, 40);
            lblRolesTitle.TabIndex = 1;
            lblRolesTitle.Text = "ROLES";
            lblRolesTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblRolesTitle.Click += CardRoles_Click;
            // 
            // lblRolesIcon
            // 
            lblRolesIcon.Cursor = Cursors.Hand;
            lblRolesIcon.Font = new Font("Segoe UI", 48F);
            lblRolesIcon.Location = new Point(80, 40);
            lblRolesIcon.Name = "lblRolesIcon";
            lblRolesIcon.Size = new Size(120, 80);
            lblRolesIcon.TabIndex = 0;
            lblRolesIcon.Text = "🔐";
            lblRolesIcon.TextAlign = ContentAlignment.MiddleCenter;
            lblRolesIcon.Click += CardRoles_Click;
            // 
            // cardUsers
            // 
            cardUsers.BackColor = Color.White;
            cardUsers.BorderStyle = BorderStyle.FixedSingle;
            cardUsers.Controls.Add(lblUsersDesc);
            cardUsers.Controls.Add(lblUsersTitle);
            cardUsers.Controls.Add(lblUsersIcon);
            cardUsers.Cursor = Cursors.Hand;
            cardUsers.Location = new Point(356, 53);
            cardUsers.Margin = new Padding(3, 3, 20, 3);
            cardUsers.Name = "cardUsers";
            cardUsers.Size = new Size(280, 280);
            cardUsers.TabIndex = 1;
            cardUsers.Click += CardUsers_Click;
            cardUsers.MouseEnter += Card_MouseEnter;
            cardUsers.MouseLeave += Card_MouseLeave;
            // 
            // lblUsersDesc
            // 
            lblUsersDesc.Cursor = Cursors.Hand;
            lblUsersDesc.Font = new Font("Segoe UI", 11F);
            lblUsersDesc.ForeColor = Color.FromArgb(108, 117, 125);
            lblUsersDesc.Location = new Point(20, 170);
            lblUsersDesc.Name = "lblUsersDesc";
            lblUsersDesc.Size = new Size(240, 80);
            lblUsersDesc.TabIndex = 2;
            lblUsersDesc.Text = "Manage database users\r\nCreate & edit users\r\nAssign roles & privileges";
            lblUsersDesc.TextAlign = ContentAlignment.TopCenter;
            lblUsersDesc.Click += CardUsers_Click;
            // 
            // lblUsersTitle
            // 
            lblUsersTitle.Cursor = Cursors.Hand;
            lblUsersTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblUsersTitle.ForeColor = Color.FromArgb(33, 37, 41);
            lblUsersTitle.Location = new Point(20, 130);
            lblUsersTitle.Name = "lblUsersTitle";
            lblUsersTitle.Size = new Size(240, 40);
            lblUsersTitle.TabIndex = 1;
            lblUsersTitle.Text = "USERS";
            lblUsersTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblUsersTitle.Click += CardUsers_Click;
            // 
            // lblUsersIcon
            // 
            lblUsersIcon.Cursor = Cursors.Hand;
            lblUsersIcon.Font = new Font("Segoe UI", 48F);
            lblUsersIcon.Location = new Point(80, 40);
            lblUsersIcon.Name = "lblUsersIcon";
            lblUsersIcon.Size = new Size(120, 80);
            lblUsersIcon.TabIndex = 0;
            lblUsersIcon.Text = "👤";
            lblUsersIcon.TextAlign = ContentAlignment.MiddleCenter;
            lblUsersIcon.Click += CardUsers_Click;
            // 
            // cardHospitalUser
            // 
            cardHospitalUser.BackColor = Color.White;
            cardHospitalUser.BorderStyle = BorderStyle.FixedSingle;
            cardHospitalUser.Controls.Add(lblHospitalUserDesc);
            cardHospitalUser.Controls.Add(lblHospitalUserTitle);
            cardHospitalUser.Controls.Add(lblHospitalUserIcon);
            cardHospitalUser.Cursor = Cursors.Hand;
            cardHospitalUser.Location = new Point(659, 53);
            cardHospitalUser.Margin = new Padding(3, 3, 20, 3);
            cardHospitalUser.Name = "cardHospitalUser";
            cardHospitalUser.Size = new Size(280, 280);
            cardHospitalUser.TabIndex = 2;
            cardHospitalUser.Click += CardHospitalUser_Click;
            cardHospitalUser.MouseEnter += Card_MouseEnter;
            cardHospitalUser.MouseLeave += Card_MouseLeave;
            // 
            // lblHospitalUserDesc
            // 
            lblHospitalUserDesc.Cursor = Cursors.Hand;
            lblHospitalUserDesc.Font = new Font("Segoe UI", 11F);
            lblHospitalUserDesc.ForeColor = Color.FromArgb(108, 117, 125);
            lblHospitalUserDesc.Location = new Point(20, 170);
            lblHospitalUserDesc.Name = "lblHospitalUserDesc";
            lblHospitalUserDesc.Size = new Size(240, 80);
            lblHospitalUserDesc.TabIndex = 2;
            lblHospitalUserDesc.Text = "Manage patients & employees\r\nCreate hospital users\r\nUpdate employee labels";
            lblHospitalUserDesc.TextAlign = ContentAlignment.TopCenter;
            lblHospitalUserDesc.Click += CardHospitalUser_Click;
            // 
            // lblHospitalUserTitle
            // 
            lblHospitalUserTitle.Cursor = Cursors.Hand;
            lblHospitalUserTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblHospitalUserTitle.ForeColor = Color.FromArgb(33, 37, 41);
            lblHospitalUserTitle.Location = new Point(20, 130);
            lblHospitalUserTitle.Name = "lblHospitalUserTitle";
            lblHospitalUserTitle.Size = new Size(240, 40);
            lblHospitalUserTitle.TabIndex = 1;
            lblHospitalUserTitle.Text = "HOSPITAL USER";
            lblHospitalUserTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblHospitalUserTitle.Click += CardHospitalUser_Click;
            // 
            // lblHospitalUserIcon
            // 
            lblHospitalUserIcon.Cursor = Cursors.Hand;
            lblHospitalUserIcon.Font = new Font("Segoe UI", 48F);
            lblHospitalUserIcon.Location = new Point(80, 40);
            lblHospitalUserIcon.Name = "lblHospitalUserIcon";
            lblHospitalUserIcon.Size = new Size(120, 80);
            lblHospitalUserIcon.TabIndex = 0;
            lblHospitalUserIcon.Text = "🏥";
            lblHospitalUserIcon.TextAlign = ContentAlignment.MiddleCenter;
            lblHospitalUserIcon.Click += CardHospitalUser_Click;
            // 
            // cardAudit
            // 
            cardAudit.BackColor = Color.White;
            cardAudit.BorderStyle = BorderStyle.FixedSingle;
            cardAudit.Controls.Add(lblAuditDesc);
            cardAudit.Controls.Add(lblAuditTitle);
            cardAudit.Controls.Add(lblAuditIcon);
            cardAudit.Cursor = Cursors.Hand;
            cardAudit.Location = new Point(53, 339);
            cardAudit.Margin = new Padding(3, 3, 20, 3);
            cardAudit.Name = "cardAudit";
            cardAudit.Size = new Size(280, 280);
            cardAudit.TabIndex = 3;
            cardAudit.Click += CardAudit_Click;
            cardAudit.MouseEnter += Card_MouseEnter;
            cardAudit.MouseLeave += Card_MouseLeave;
            // 
            // lblAuditDesc
            // 
            lblAuditDesc.Cursor = Cursors.Hand;
            lblAuditDesc.Font = new Font("Segoe UI", 11F);
            lblAuditDesc.ForeColor = Color.FromArgb(108, 117, 125);
            lblAuditDesc.Location = new Point(20, 170);
            lblAuditDesc.Name = "lblAuditDesc";
            lblAuditDesc.Size = new Size(240, 80);
            lblAuditDesc.TabIndex = 2;
            lblAuditDesc.Text = "View audit options\r\nView audit trail\r\nMonitor database activities";
            lblAuditDesc.TextAlign = ContentAlignment.TopCenter;
            lblAuditDesc.Click += CardAudit_Click;
            // 
            // lblAuditTitle
            // 
            lblAuditTitle.Cursor = Cursors.Hand;
            lblAuditTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblAuditTitle.ForeColor = Color.FromArgb(33, 37, 41);
            lblAuditTitle.Location = new Point(20, 130);
            lblAuditTitle.Name = "lblAuditTitle";
            lblAuditTitle.Size = new Size(240, 40);
            lblAuditTitle.TabIndex = 1;
            lblAuditTitle.Text = "AUDIT";
            lblAuditTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblAuditTitle.Click += CardAudit_Click;
            // 
            // lblAuditIcon
            // 
            lblAuditIcon.Cursor = Cursors.Hand;
            lblAuditIcon.Font = new Font("Segoe UI", 48F);
            lblAuditIcon.Location = new Point(80, 40);
            lblAuditIcon.Name = "lblAuditIcon";
            lblAuditIcon.Size = new Size(120, 80);
            lblAuditIcon.TabIndex = 0;
            lblAuditIcon.Text = "📋";
            lblAuditIcon.TextAlign = ContentAlignment.MiddleCenter;
            lblAuditIcon.Click += CardAudit_Click;
            // 
            // HomeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 242, 245);
            ClientSize = new Size(1011, 800);
            Controls.Add(pnlDashboard);
            Controls.Add(pnlHeader);
            MinimumSize = new Size(900, 650);
            Name = "HomeForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Oracle Access Control Manager";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlDashboard.ResumeLayout(false);
            cardRoles.ResumeLayout(false);
            cardUsers.ResumeLayout(false);
            cardHospitalUser.ResumeLayout(false);
            cardAudit.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblUser;
        private Button btnLogout;
        private FlowLayoutPanel pnlDashboard;
        private Panel cardRoles;
        private Label lblRolesIcon;
        private Label lblRolesTitle;
        private Label lblRolesDesc;
        private Panel cardUsers;
        private Label lblUsersIcon;
        private Label lblUsersTitle;
        private Label lblUsersDesc;
        private Panel cardHospitalUser;
        private Label lblHospitalUserIcon;
        private Label lblHospitalUserTitle;
        private Label lblHospitalUserDesc;
        private Panel cardAudit;
        private Label lblAuditIcon;
        private Label lblAuditTitle;
        private Label lblAuditDesc;
    }
}