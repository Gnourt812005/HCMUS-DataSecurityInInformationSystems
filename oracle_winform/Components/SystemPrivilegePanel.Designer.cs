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
            pnlWithAdmin = new Panel();
            chkWithAdminOption = new CheckBox();
            GrantBtn = new Button();
            RevokeBtn = new Button();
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
            chkSystemPrivileges.Size = new Size(450, 292);
            chkSystemPrivileges.TabIndex = 1;
            chkSystemPrivileges.ItemCheck += ChkSystemPrivileges_ItemCheck;
            // 
            // pnlWithAdmin
            // 
            pnlWithAdmin.BorderStyle = BorderStyle.FixedSingle;
            pnlWithAdmin.Location = new Point(466, 65);
            pnlWithAdmin.Name = "pnlWithAdmin";
            pnlWithAdmin.Size = new Size(250, 267);
            pnlWithAdmin.TabIndex = 2;
            // 
            // chkWithAdminOption
            // 
            chkWithAdminOption.AutoSize = true;
            chkWithAdminOption.Location = new Point(466, 40);
            chkWithAdminOption.Name = "chkWithAdminOption";
            chkWithAdminOption.Size = new Size(130, 19);
            chkWithAdminOption.TabIndex = 0;
            chkWithAdminOption.Text = "With Admin Option";
            chkWithAdminOption.UseVisualStyleBackColor = true;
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
            GrantBtn.Size = new Size(306, 40);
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
            RevokeBtn.Location = new Point(410, 339);
            RevokeBtn.Name = "RevokeBtn";
            RevokeBtn.Size = new Size(306, 40);
            RevokeBtn.TabIndex = 6;
            RevokeBtn.Text = "Revoke Privileges";
            RevokeBtn.UseVisualStyleBackColor = false;
            RevokeBtn.Click += RevokeBtn_Click;
            // 
            // SystemPrivilegePanel
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(chkWithAdminOption);
            Controls.Add(RevokeBtn);
            Controls.Add(GrantBtn);
            Controls.Add(pnlWithAdmin);
            Controls.Add(chkSystemPrivileges);
            Controls.Add(lblTitle);
            Name = "SystemPrivilegePanel";
            Size = new Size(724, 393);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private CheckedListBox chkSystemPrivileges;
        private Panel pnlWithAdmin;
        private CheckBox chkWithAdminOption;
        private Button GrantBtn;
        private Button RevokeBtn;
    }
}