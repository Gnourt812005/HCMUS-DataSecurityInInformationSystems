namespace oracle_winform.Forms.MedicalRecord
{
    partial class MedicalRecordListView
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.Button btnViewDetail;
        private System.Windows.Forms.Button btnAllocate;
        private System.Windows.Forms.DataGridView dgvMedicalRecords;
        private System.Windows.Forms.Panel footerPanel;
        private System.Windows.Forms.Button btnPreviousPage;
        private System.Windows.Forms.Label lblPageInfo;
        private System.Windows.Forms.Button btnNextPage;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaHsba;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaBn;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNgay;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaKhoa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaBs;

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
            headerPanel = new System.Windows.Forms.Panel();
            lblTitle = new System.Windows.Forms.Label();
            btnCreate = new System.Windows.Forms.Button();
            btnViewDetail = new System.Windows.Forms.Button();
            btnAllocate = new System.Windows.Forms.Button();
            dgvMedicalRecords = new System.Windows.Forms.DataGridView();
            colMaHsba = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colMaBn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colNgay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colMaKhoa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colMaBs = new System.Windows.Forms.DataGridViewTextBoxColumn();
            footerPanel = new System.Windows.Forms.Panel();
            btnPreviousPage = new System.Windows.Forms.Button();
            lblPageInfo = new System.Windows.Forms.Label();
            btnNextPage = new System.Windows.Forms.Button();
            headerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMedicalRecords).BeginInit();
            footerPanel.SuspendLayout();
            SuspendLayout();
            // 
            // headerPanel
            // 
            headerPanel.Controls.Add(lblTitle);
            headerPanel.Controls.Add(btnCreate);
            headerPanel.Controls.Add(btnViewDetail);
            headerPanel.Controls.Add(btnAllocate);
            headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            headerPanel.Location = new System.Drawing.Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new System.Drawing.Size(884, 56);
            headerPanel.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            lblTitle.Location = new System.Drawing.Point(12, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(189, 21);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Danh sách hồ sơ bệnh án";
            // 
            // btnCreate
            // 
            btnCreate.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnCreate.Location = new System.Drawing.Point(772, 12);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new System.Drawing.Size(100, 32);
            btnCreate.TabIndex = 2;
            btnCreate.Text = "Tạo mới";
            btnCreate.UseVisualStyleBackColor = true;
            // 
            // btnViewDetail
            // 
            btnViewDetail.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnViewDetail.Location = new System.Drawing.Point(666, 12);
            btnViewDetail.Name = "btnViewDetail";
            btnViewDetail.Size = new System.Drawing.Size(100, 32);
            btnViewDetail.TabIndex = 1;
            btnViewDetail.Text = "Xem chi tiết";
            btnViewDetail.UseVisualStyleBackColor = true;
            // 
            // btnAllocate
            // 
            btnAllocate.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnAllocate.Location = new System.Drawing.Point(560, 12);
            btnAllocate.Name = "btnAllocate";
            btnAllocate.Size = new System.Drawing.Size(100, 32);
            btnAllocate.TabIndex = 3;
            btnAllocate.Text = "Điều phối";
            btnAllocate.UseVisualStyleBackColor = true;
            // 
            // dgvMedicalRecords
            // 
            dgvMedicalRecords.AllowUserToAddRows = false;
            dgvMedicalRecords.AllowUserToDeleteRows = false;
            dgvMedicalRecords.AutoGenerateColumns = false;
            dgvMedicalRecords.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMedicalRecords.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colMaHsba, colMaBn, colNgay, colMaKhoa, colMaBs });
            dgvMedicalRecords.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvMedicalRecords.Location = new System.Drawing.Point(0, 56);
            dgvMedicalRecords.MultiSelect = false;
            dgvMedicalRecords.Name = "dgvMedicalRecords";
            dgvMedicalRecords.ReadOnly = true;
            dgvMedicalRecords.RowHeadersVisible = false;
            dgvMedicalRecords.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvMedicalRecords.Size = new System.Drawing.Size(884, 413);
            dgvMedicalRecords.TabIndex = 1;
            // 
            // colMaHsba
            // 
            colMaHsba.DataPropertyName = "MaHsba";
            colMaHsba.HeaderText = "Mã HSBA";
            colMaHsba.Name = "colMaHsba";
            colMaHsba.ReadOnly = true;
            colMaHsba.Width = 80;
            // 
            // colMaBn
            // 
            colMaBn.DataPropertyName = "MaBn";
            colMaBn.HeaderText = "Mã BN";
            colMaBn.Name = "colMaBn";
            colMaBn.ReadOnly = true;
            colMaBn.Width = 80;
            // 
            // colNgay
            // 
            colNgay.DataPropertyName = "Ngay";
            colNgay.DefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle { Format = "dd/MM/yyyy" };
            colNgay.HeaderText = "Ngày";
            colNgay.Name = "colNgay";
            colNgay.ReadOnly = true;
            colNgay.Width = 100;
            // 
            // colMaKhoa
            // 
            colMaKhoa.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            colMaKhoa.DataPropertyName = "MaKhoa";
            colMaKhoa.HeaderText = "Mã Khoa";
            colMaKhoa.Name = "colMaKhoa";
            colMaKhoa.ReadOnly = true;
            // 
            // colMaBs
            // 
            colMaBs.DataPropertyName = "MaBs";
            colMaBs.HeaderText = "Mã BS";
            colMaBs.Name = "colMaBs";
            colMaBs.ReadOnly = true;
            colMaBs.Width = 80;
            // 
            // footerPanel
            // 
            footerPanel.Controls.Add(btnPreviousPage);
            footerPanel.Controls.Add(lblPageInfo);
            footerPanel.Controls.Add(btnNextPage);
            footerPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            footerPanel.Location = new System.Drawing.Point(0, 469);
            footerPanel.Name = "footerPanel";
            footerPanel.Size = new System.Drawing.Size(884, 42);
            footerPanel.TabIndex = 2;
            // 
            // btnPreviousPage
            // 
            btnPreviousPage.Location = new System.Drawing.Point(326, 8);
            btnPreviousPage.Name = "btnPreviousPage";
            btnPreviousPage.Size = new System.Drawing.Size(90, 26);
            btnPreviousPage.TabIndex = 0;
            btnPreviousPage.Text = "< Previous";
            btnPreviousPage.UseVisualStyleBackColor = true;
            // 
            // lblPageInfo
            // 
            lblPageInfo.Location = new System.Drawing.Point(422, 12);
            lblPageInfo.Name = "lblPageInfo";
            lblPageInfo.Size = new System.Drawing.Size(120, 18);
            lblPageInfo.TabIndex = 1;
            lblPageInfo.Text = "Page 1 / 1";
            lblPageInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnNextPage
            // 
            btnNextPage.Location = new System.Drawing.Point(548, 8);
            btnNextPage.Name = "btnNextPage";
            btnNextPage.Size = new System.Drawing.Size(90, 26);
            btnNextPage.TabIndex = 2;
            btnNextPage.Text = "Next >";
            btnNextPage.UseVisualStyleBackColor = true;
            // 
            // MedicalRecordListView
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(884, 511);
            Controls.Add(dgvMedicalRecords);
            Controls.Add(footerPanel);
            Controls.Add(headerPanel);
            Name = "MedicalRecordListView";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Medical Records";
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMedicalRecords).EndInit();
            footerPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
    }
}