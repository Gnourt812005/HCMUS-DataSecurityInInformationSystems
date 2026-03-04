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
            btnSave = new Button();
            pnlWithAdmin.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitle.Location = new Point(10, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(151, 21);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "System Privileges";
            // 
            // chkSystemPrivileges
            // 
            chkSystemPrivileges.CheckOnClick = true;
            chkSystemPrivileges.FormattingEnabled = true;
            chkSystemPrivileges.Location = new Point(10, 40);
            chkSystemPrivileges.Name = "chkSystemPrivileges";
            chkSystemPrivileges.Size = new Size(450, 256);
            chkSystemPrivileges.TabIndex = 1;
            chkSystemPrivileges.ItemCheck += ChkSystemPrivileges_ItemCheck;
            // 
            // pnlWithAdmin
            // 
            pnlWithAdmin.BorderStyle = BorderStyle.FixedSingle;
            pnlWithAdmin.Controls.Add(chkWithAdminOption);
            pnlWithAdmin.Location = new Point(470, 40);
            pnlWithAdmin.Name = "pnlWithAdmin";
            pnlWithAdmin.Size = new Size(200, 256);
            pnlWithAdmin.TabIndex = 2;
            // 
            // chkWithAdminOption
            // 
            chkWithAdminOption.AutoSize = true;
            chkWithAdminOption.Location = new Point(10, 10);
            chkWithAdminOption.Name = "chkWithAdminOption";
            chkWithAdminOption.Size = new Size(134, 19);
            chkWithAdminOption.TabIndex = 0;
            chkWithAdminOption.Text = "With Admin Option";
            chkWithAdminOption.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(13, 110, 253);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(10, 310);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(660, 40);
            btnSave.TabIndex = 3;
            btnSave.Text = "Save System Privileges";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += BtnSave_Click;
            // 
            // SystemPrivilegePanel
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnSave);
            Controls.Add(pnlWithAdmin);
            Controls.Add(chkSystemPrivileges);
            Controls.Add(lblTitle);
            Name = "SystemPrivilegePanel";
            Size = new Size(680, 360);
            pnlWithAdmin.ResumeLayout(false);
            pnlWithAdmin.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private CheckedListBox chkSystemPrivileges;
        private Panel pnlWithAdmin;
        private CheckBox chkWithAdminOption;
        private Button btnSave;
    }
}