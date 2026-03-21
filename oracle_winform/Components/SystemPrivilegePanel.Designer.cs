namespace oracle_winform.Components
{
    partial class SystemPrivilegePanel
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            chkSystemPrivileges = new CheckedListBox();
            chkWithAdminOption = new CheckBox();
            GrantBtn = new Button();
            RevokeBtn = new Button();
            chkAdminOptionPrivileges = new CheckedListBox();
            pnlCurrentPrivileges = new Panel();
            lblCurrentPrivilegesTitle = new Label();
            lblCurrentSysPrivilegesValue = new Label();
            btnPrevPage = new Button();
            btnNextPage = new Button();
            lblPageInfo = new Label();
            pnlCurrentPrivileges.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitle.Location = new Point(10, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(144, 21);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "System Privileges";
            // 
            // chkSystemPrivileges
            // 
            chkSystemPrivileges.CheckOnClick = true;
            chkSystemPrivileges.FormattingEnabled = true;
            chkSystemPrivileges.Location = new Point(10, 40);
            chkSystemPrivileges.Name = "chkSystemPrivileges";
            chkSystemPrivileges.Size = new Size(248, 258);
            chkSystemPrivileges.TabIndex = 1;
            chkSystemPrivileges.ItemCheck += ChkSystemPrivileges_ItemCheck;
            // 
            // chkWithAdminOption
            // 
            chkWithAdminOption.AutoSize = true;
            chkWithAdminOption.Location = new Point(264, 40);
            chkWithAdminOption.Name = "chkWithAdminOption";
            chkWithAdminOption.Size = new Size(130, 19);
            chkWithAdminOption.TabIndex = 0;
            chkWithAdminOption.Text = "With Admin Option";
            chkWithAdminOption.UseVisualStyleBackColor = true;
            chkWithAdminOption.CheckedChanged += chkWithAdminOption_CheckedChanged;
            // 
            // GrantBtn
            // 
            GrantBtn.BackColor = Color.Blue;
            GrantBtn.FlatAppearance.BorderSize = 0;
            GrantBtn.FlatStyle = FlatStyle.Flat;
            GrantBtn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            GrantBtn.ForeColor = Color.White;
            GrantBtn.Location = new Point(10, 339);
            GrantBtn.Name = "GrantBtn";
            GrantBtn.Size = new Size(384, 40);
            GrantBtn.TabIndex = 5;
            GrantBtn.Text = "Grant Privileges";
            GrantBtn.UseVisualStyleBackColor = false;
            GrantBtn.Click += GrantBtn_Click;
            // 
            // RevokeBtn
            // 
            RevokeBtn.BackColor = Color.Red;
            RevokeBtn.FlatAppearance.BorderSize = 0;
            RevokeBtn.FlatStyle = FlatStyle.Flat;
            RevokeBtn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            RevokeBtn.ForeColor = Color.White;
            RevokeBtn.Location = new Point(400, 338);
            RevokeBtn.Name = "RevokeBtn";
            RevokeBtn.Size = new Size(337, 40);
            RevokeBtn.TabIndex = 6;
            RevokeBtn.Text = "Revoke Privileges";
            RevokeBtn.UseVisualStyleBackColor = false;
            RevokeBtn.Click += RevokeBtn_Click;
            // 
            // chkAdminOptionPrivileges
            // 
            chkAdminOptionPrivileges.CheckOnClick = true;
            chkAdminOptionPrivileges.Enabled = false;
            chkAdminOptionPrivileges.FormattingEnabled = true;
            chkAdminOptionPrivileges.Items.AddRange(new object[] { "chkAdminOptions" });
            chkAdminOptionPrivileges.Location = new Point(264, 58);
            chkAdminOptionPrivileges.Name = "chkAdminOptionPrivileges";
            chkAdminOptionPrivileges.Size = new Size(226, 240);
            chkAdminOptionPrivileges.TabIndex = 7;
            chkAdminOptionPrivileges.Visible = false;
            // 
            // pnlCurrentPrivileges
            // 
            pnlCurrentPrivileges.BackColor = Color.FromArgb(255, 250, 205);
            pnlCurrentPrivileges.BorderStyle = BorderStyle.FixedSingle;
            pnlCurrentPrivileges.Controls.Add(lblCurrentPrivilegesTitle);
            pnlCurrentPrivileges.Controls.Add(lblCurrentSysPrivilegesValue);
            pnlCurrentPrivileges.Location = new Point(496, 40);
            pnlCurrentPrivileges.Name = "pnlCurrentPrivileges";
            pnlCurrentPrivileges.Padding = new Padding(10);
            pnlCurrentPrivileges.Size = new Size(241, 258);
            pnlCurrentPrivileges.TabIndex = 8;
            // 
            // lblCurrentPrivilegesTitle
            // 
            lblCurrentPrivilegesTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCurrentPrivilegesTitle.ForeColor = Color.FromArgb(133, 100, 4);
            lblCurrentPrivilegesTitle.Location = new Point(-1, -1);
            lblCurrentPrivilegesTitle.Name = "lblCurrentPrivilegesTitle";
            lblCurrentPrivilegesTitle.Size = new Size(241, 18);
            lblCurrentPrivilegesTitle.TabIndex = 0;
            lblCurrentPrivilegesTitle.Text = "📋 Current Granted Privileges";
            // 
            // lblCurrentSysPrivilegesValue
            // 
            lblCurrentSysPrivilegesValue.Font = new Font("Segoe UI", 9F);
            lblCurrentSysPrivilegesValue.ForeColor = Color.FromArgb(133, 100, 4);
            lblCurrentSysPrivilegesValue.Location = new Point(-1, 26);
            lblCurrentSysPrivilegesValue.Name = "lblCurrentSysPrivilegesValue";
            lblCurrentSysPrivilegesValue.Size = new Size(241, 220);
            lblCurrentSysPrivilegesValue.TabIndex = 1;
            lblCurrentSysPrivilegesValue.Text = "No object selected";
            // 
            // btnPrevPage
            // 
            btnPrevPage.Location = new Point(10, 305);
            btnPrevPage.Name = "btnPrevPage";
            btnPrevPage.Size = new Size(55, 25);
            btnPrevPage.TabIndex = 9;
            btnPrevPage.Text = "<";
            btnPrevPage.UseVisualStyleBackColor = true;
            btnPrevPage.Click += BtnPrevPage_Click;
            // 
            // lblPageInfo
            // 
            lblPageInfo.Location = new Point(70, 309);
            lblPageInfo.Name = "lblPageInfo";
            lblPageInfo.Size = new Size(130, 15);
            lblPageInfo.TabIndex = 10;
            lblPageInfo.Text = "Page 1 / 1";
            lblPageInfo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnNextPage
            // 
            btnNextPage.Location = new Point(205, 305);
            btnNextPage.Name = "btnNextPage";
            btnNextPage.Size = new Size(55, 25);
            btnNextPage.TabIndex = 11;
            btnNextPage.Text = ">";
            btnNextPage.UseVisualStyleBackColor = true;
            btnNextPage.Click += BtnNextPage_Click;
            // 
            // SystemPrivilegePanel
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnNextPage);
            Controls.Add(lblPageInfo);
            Controls.Add(btnPrevPage);
            Controls.Add(pnlCurrentPrivileges);
            Controls.Add(chkAdminOptionPrivileges);
            Controls.Add(chkWithAdminOption);
            Controls.Add(RevokeBtn);
            Controls.Add(GrantBtn);
            Controls.Add(chkSystemPrivileges);
            Controls.Add(lblTitle);
            Name = "SystemPrivilegePanel";
            Size = new Size(746, 393);
            pnlCurrentPrivileges.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private CheckedListBox chkSystemPrivileges;
        private CheckBox chkWithAdminOption;
        private Button GrantBtn;
        private Button RevokeBtn;
        private CheckedListBox chkAdminOptionPrivileges;
        private Panel pnlCurrentPrivileges;
        private Label lblCurrentPrivilegesTitle;
        private Label lblCurrentSysPrivilegesValue;
        private Button btnPrevPage;
        private Button btnNextPage;
        private Label lblPageInfo;
    }
}