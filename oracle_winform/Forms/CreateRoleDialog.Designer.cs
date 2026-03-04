namespace oracle_winform.Forms
{
    partial class CreateRoleDialog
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
            lblRoleName = new Label();
            txtRoleName = new TextBox();
            chkHasPassword = new CheckBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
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
            lblTitle.Text = "Create New Role";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblRoleName
            // 
            lblRoleName.AutoSize = true;
            lblRoleName.Font = new Font("Segoe UI", 10F);
            lblRoleName.Location = new Point(20, 65);
            lblRoleName.Name = "lblRoleName";
            lblRoleName.Size = new Size(82, 19);
            lblRoleName.TabIndex = 1;
            lblRoleName.Text = "Role Name:";
            // 
            // txtRoleName
            // 
            txtRoleName.CharacterCasing = CharacterCasing.Upper;
            txtRoleName.Font = new Font("Segoe UI", 10F);
            txtRoleName.Location = new Point(20, 88);
            txtRoleName.Name = "txtRoleName";
            txtRoleName.Size = new Size(380, 25);
            txtRoleName.TabIndex = 2;
            // 
            // chkHasPassword
            // 
            chkHasPassword.AutoSize = true;
            chkHasPassword.Font = new Font("Segoe UI", 10F);
            chkHasPassword.Location = new Point(20, 128);
            chkHasPassword.Name = "chkHasPassword";
            chkHasPassword.Size = new Size(148, 23);
            chkHasPassword.TabIndex = 3;
            chkHasPassword.Text = "Password Required";
            chkHasPassword.UseVisualStyleBackColor = true;
            chkHasPassword.CheckedChanged += ChkHasPassword_CheckedChanged;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 10F);
            lblPassword.Location = new Point(20, 158);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(73, 19);
            lblPassword.TabIndex = 4;
            lblPassword.Text = "Password:";
            lblPassword.Visible = false;
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 10F);
            txtPassword.Location = new Point(20, 181);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '●';
            txtPassword.Size = new Size(380, 25);
            txtPassword.TabIndex = 5;
            txtPassword.Visible = false;
            // 
            // btnCreate
            // 
            btnCreate.BackColor = Color.FromArgb(13, 110, 253);
            btnCreate.FlatAppearance.BorderSize = 0;
            btnCreate.FlatStyle = FlatStyle.Flat;
            btnCreate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCreate.ForeColor = Color.White;
            btnCreate.Location = new Point(210, 225);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(95, 35);
            btnCreate.TabIndex = 6;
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
            btnCancel.Location = new Point(315, 225);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(85, 35);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += BtnCancel_Click;
            // 
            // CreateRoleDialog
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(420, 280);
            Controls.Add(btnCancel);
            Controls.Add(btnCreate);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(chkHasPassword);
            Controls.Add(txtRoleName);
            Controls.Add(lblRoleName);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CreateRoleDialog";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Create New Role";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblRoleName;
        private TextBox txtRoleName;
        private CheckBox chkHasPassword;
        private Label lblPassword;
        private TextBox txtPassword;
        private Button btnCreate;
        private Button btnCancel;
    }
}