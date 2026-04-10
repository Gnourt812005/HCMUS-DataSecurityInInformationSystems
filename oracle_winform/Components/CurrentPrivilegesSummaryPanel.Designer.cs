namespace oracle_winform.Components
{
    partial class CurrentPrivilegesSummaryPanel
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            btnTogglePrivilegeType = new Button();
            btnRevoke = new Button();
            lblTitle = new Label();
            dgvPrivileges = new DataGridView();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPrivileges).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(240, 240, 240);
            pnlHeader.BorderStyle = BorderStyle.FixedSingle;
            pnlHeader.Controls.Add(btnRevoke);
            pnlHeader.Controls.Add(btnTogglePrivilegeType);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(10);
            pnlHeader.Size = new Size(800, 60);
            pnlHeader.TabIndex = 0;
            // 
            // btnRevoke
            // 
            btnRevoke.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRevoke.BackColor = Color.FromArgb(220, 53, 69);
            btnRevoke.FlatStyle = FlatStyle.Flat;
            btnRevoke.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRevoke.ForeColor = Color.White;
            btnRevoke.Location = new Point(490, 17);
            btnRevoke.Name = "btnRevoke";
            btnRevoke.Size = new Size(100, 28);
            btnRevoke.TabIndex = 2;
            btnRevoke.Text = "🗑️ Revoke";
            btnRevoke.UseVisualStyleBackColor = false;
            btnRevoke.Click += BtnRevoke_Click;
            // 
            // btnTogglePrivilegeType
            // 
            btnTogglePrivilegeType.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTogglePrivilegeType.BackColor = Color.FromArgb(13, 110, 253);
            btnTogglePrivilegeType.FlatStyle = FlatStyle.Flat;
            btnTogglePrivilegeType.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTogglePrivilegeType.ForeColor = Color.White;
            btnTogglePrivilegeType.Location = new Point(605, 17);
            btnTogglePrivilegeType.Name = "btnTogglePrivilegeType";
            btnTogglePrivilegeType.Size = new Size(175, 28);
            btnTogglePrivilegeType.TabIndex = 1;
            btnTogglePrivilegeType.Tag = "Object";
            btnTogglePrivilegeType.Text = "🔐 Show System Privileges";
            btnTogglePrivilegeType.UseVisualStyleBackColor = false;
            btnTogglePrivilegeType.Click += BtnTogglePrivilegeType_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitle.Location = new Point(10, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(240, 21);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "📦 Current Object Privileges";
            // 
            // dgvPrivileges
            // 
            dgvPrivileges.AllowUserToAddRows = false;
            dgvPrivileges.AllowUserToDeleteRows = false;
            dgvPrivileges.BackgroundColor = Color.White;
            dgvPrivileges.BorderStyle = BorderStyle.FixedSingle;
            dgvPrivileges.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPrivileges.Dock = DockStyle.Fill;
            dgvPrivileges.Location = new Point(0, 60);
            dgvPrivileges.Name = "dgvPrivileges";
            dgvPrivileges.ReadOnly = true;
            dgvPrivileges.RowHeadersWidth = 51;
            dgvPrivileges.Size = new Size(800, 440);
            dgvPrivileges.TabIndex = 1;
            // 
            // CurrentPrivilegesSummaryPanel
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvPrivileges);
            Controls.Add(pnlHeader);
            Name = "CurrentPrivilegesSummaryPanel";
            Size = new Size(800, 500);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPrivileges).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Button btnTogglePrivilegeType;
        private Button btnRevoke;
        private DataGridView dgvPrivileges;
    }
}
