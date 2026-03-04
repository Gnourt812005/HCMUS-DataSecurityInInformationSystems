namespace oracle_winform.Forms
{
    partial class RolesForm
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
            txtSearch = new TextBox();
            btnCreateRole = new Button();
            btnBack = new Button();
            dgvRoles = new DataGridView();
            colName = new DataGridViewTextBoxColumn();
            colUsers = new DataGridViewTextBoxColumn();
            colCreated = new DataGridViewTextBoxColumn();
            colHasPassword = new DataGridViewTextBoxColumn();
            btnPrevious = new Button();
            btnNext = new Button();
            lblPageInfo = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvRoles).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.Location = new Point(91, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(222, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Role Management";
            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSearch.Location = new Point(544, 27);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search roles...";
            txtSearch.Size = new Size(250, 23);
            txtSearch.TabIndex = 1;
            txtSearch.KeyDown += TxtSearch_KeyDown;
            // 
            // btnCreateRole
            // 
            btnCreateRole.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCreateRole.BackColor = Color.FromArgb(0, 102, 204);
            btnCreateRole.FlatStyle = FlatStyle.Flat;
            btnCreateRole.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCreateRole.ForeColor = Color.White;
            btnCreateRole.Location = new Point(800, 20);
            btnCreateRole.Name = "btnCreateRole";
            btnCreateRole.Size = new Size(150, 35);
            btnCreateRole.TabIndex = 3;
            btnCreateRole.Text = "Create New Role";
            btnCreateRole.UseVisualStyleBackColor = false;
            btnCreateRole.Click += BtnCreateRole_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(108, 117, 125);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(20, 20);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(65, 35);
            btnBack.TabIndex = 8;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += BtnBack_Click;
            // 
            // dgvRoles
            // 
            dgvRoles.AllowUserToAddRows = false;
            dgvRoles.AllowUserToDeleteRows = false;
            dgvRoles.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvRoles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRoles.BackgroundColor = SystemColors.Window;
            dgvRoles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRoles.Columns.AddRange(new DataGridViewColumn[] { colName, colUsers, colCreated, colHasPassword });
            dgvRoles.Location = new Point(20, 70);
            dgvRoles.MultiSelect = false;
            dgvRoles.Name = "dgvRoles";
            dgvRoles.ReadOnly = true;
            dgvRoles.RowHeadersVisible = false;
            dgvRoles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRoles.Size = new Size(930, 450);
            dgvRoles.TabIndex = 4;
            dgvRoles.CellDoubleClick += DgvRoles_CellDoubleClick;
            dgvRoles.AutoGenerateColumns = false;
            // 
            // colName
            // 
            colName.DataPropertyName = "Name";
            colName.HeaderText = "Role Name";
            colName.Name = "colName";
            colName.ReadOnly = true;
            colName.FillWeight = 40F;
            // 
            // colUsers
            // 
            colUsers.DataPropertyName = "GrantedUsers";
            colUsers.HeaderText = "Users";
            colUsers.Name = "colUsers";
            colUsers.ReadOnly = true;
            // 
            // colCreated
            // 
            colCreated.DataPropertyName = "CreatedFormatted";
            colCreated.HeaderText = "Created";
            colCreated.Name = "colCreated";
            colCreated.ReadOnly = true;
            // 
            // colHasPassword
            // 
            colHasPassword.DataPropertyName = "HasPassword";
            colHasPassword.HeaderText = "Has Password";
            colHasPassword.Name = "colHasPassword";
            colHasPassword.ReadOnly = true;
            colHasPassword.Resizable = DataGridViewTriState.True;
            colHasPassword.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // btnPrevious
            // 
            btnPrevious.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnPrevious.Location = new Point(20, 535);
            btnPrevious.Name = "btnPrevious";
            btnPrevious.Size = new Size(100, 30);
            btnPrevious.TabIndex = 5;
            btnPrevious.Text = "◀";
            btnPrevious.UseVisualStyleBackColor = true;
            btnPrevious.Click += BtnPrevious_Click;
            // 
            // btnNext
            // 
            btnNext.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnNext.Location = new Point(850, 535);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(100, 30);
            btnNext.TabIndex = 6;
            btnNext.Text = "▶";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += BtnNext_Click;
            // 
            // lblPageInfo
            // 
            lblPageInfo.Anchor = AnchorStyles.Bottom;
            lblPageInfo.AutoSize = true;
            lblPageInfo.Location = new Point(453, 543);
            lblPageInfo.Name = "lblPageInfo";
            lblPageInfo.Size = new Size(65, 15);
            lblPageInfo.TabIndex = 7;
            lblPageInfo.Text = "Page 1 of 1";
            lblPageInfo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // RolesForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(970, 580);
            Controls.Add(btnBack);
            Controls.Add(lblPageInfo);
            Controls.Add(btnNext);
            Controls.Add(btnPrevious);
            Controls.Add(dgvRoles);
            Controls.Add(btnCreateRole);
            Controls.Add(txtSearch);
            Controls.Add(lblTitle);
            MinimumSize = new Size(800, 500);
            Name = "RolesForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Role Management";
            Load += RolesForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvRoles).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnCreateRole;
        private System.Windows.Forms.DataGridView dgvRoles;
        private System.Windows.Forms.Button btnPrevious;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Label lblPageInfo;
        private System.Windows.Forms.Button btnBack;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colUsers;
        private DataGridViewTextBoxColumn colCreated;
        private DataGridViewTextBoxColumn colHasPassword;
    }
}
