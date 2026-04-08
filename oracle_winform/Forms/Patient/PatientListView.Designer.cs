namespace oracle_winform.Forms.Patient
{
    partial class PatientListView
    {
        private System.ComponentModel.IContainer components = null;
        private Panel headerPanel;
        private Label lblTitle;
        private Button btnCreate;
        private Button btnViewDetail;
        private DataGridView dgvPatients;
        private Panel footerPanel;
        private Button btnPreviousPage;
        private Label lblPageInfo;
        private Button btnNextPage;
        private DataGridViewTextBoxColumn colMaBn;
        private DataGridViewTextBoxColumn colTenBn;
        private DataGridViewTextBoxColumn colPhai;
        private DataGridViewTextBoxColumn colNgaySinh;
        private DataGridViewTextBoxColumn colCccd;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            headerPanel = new Panel();
            lblTitle = new Label();
            btnCreate = new Button();
            btnViewDetail = new Button();
            dgvPatients = new DataGridView();
            colMaBn = new DataGridViewTextBoxColumn();
            colTenBn = new DataGridViewTextBoxColumn();
            colPhai = new DataGridViewTextBoxColumn();
            colNgaySinh = new DataGridViewTextBoxColumn();
            colCccd = new DataGridViewTextBoxColumn();
            footerPanel = new Panel();
            btnPreviousPage = new Button();
            lblPageInfo = new Label();
            btnNextPage = new Button();
            headerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPatients).BeginInit();
            footerPanel.SuspendLayout();
            SuspendLayout();
            // 
            // headerPanel
            // 
            headerPanel.Controls.Add(lblTitle);
            headerPanel.Controls.Add(btnCreate);
            headerPanel.Controls.Add(btnViewDetail);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(884, 56);
            headerPanel.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitle.Location = new Point(12, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(179, 21);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Danh sách bệnh nhân";
            // 
            // btnCreate
            // 
            btnCreate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCreate.Location = new Point(772, 12);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(100, 32);
            btnCreate.TabIndex = 2;
            btnCreate.Text = "Tạo mới";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += BtnCreate_Click;
            // 
            // btnViewDetail
            // 
            btnViewDetail.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnViewDetail.Location = new Point(666, 12);
            btnViewDetail.Name = "btnViewDetail";
            btnViewDetail.Size = new Size(100, 32);
            btnViewDetail.TabIndex = 1;
            btnViewDetail.Text = "Xem chi tiết";
            btnViewDetail.UseVisualStyleBackColor = true;
            btnViewDetail.Click += BtnViewDetail_Click;
            // 
            // dgvPatients
            // 
            dgvPatients.AllowUserToAddRows = false;
            dgvPatients.AllowUserToDeleteRows = false;
            dgvPatients.AutoGenerateColumns = false;
            dgvPatients.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPatients.Columns.AddRange(new DataGridViewColumn[] { colMaBn, colTenBn, colPhai, colNgaySinh, colCccd });
            dgvPatients.Dock = DockStyle.Fill;
            dgvPatients.Location = new Point(0, 56);
            dgvPatients.MultiSelect = false;
            dgvPatients.Name = "dgvPatients";
            dgvPatients.ReadOnly = true;
            dgvPatients.RowHeadersVisible = false;
            dgvPatients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPatients.Size = new Size(884, 413);
            dgvPatients.TabIndex = 1;
            dgvPatients.CellDoubleClick += DgvPatients_CellDoubleClick;
            // 
            // colMaBn
            // 
            colMaBn.DataPropertyName = "MaBn";
            colMaBn.HeaderText = "Mã bệnh nhân";
            colMaBn.Name = "colMaBn";
            colMaBn.ReadOnly = true;
            colMaBn.Width = 70;
            // 
            // colTenBn
            // 
            colTenBn.DataPropertyName = "TenBn";
            colTenBn.HeaderText = "Tên bệnh nhân";
            colTenBn.Name = "colTenBn";
            colTenBn.ReadOnly = true;
            colTenBn.Width = 240;
            // 
            // colPhai
            // 
            colPhai.DataPropertyName = "Phai";
            colPhai.HeaderText = "Phái";
            colPhai.Name = "colPhai";
            colPhai.ReadOnly = true;
            colPhai.Width = 80;
            // 
            // colNgaySinh
            // 
            colNgaySinh.DataPropertyName = "NgaySinh";
            colNgaySinh.DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" };
            colNgaySinh.HeaderText = "Ngày sinh";
            colNgaySinh.Name = "colNgaySinh";
            colNgaySinh.ReadOnly = true;
            colNgaySinh.Width = 120;
            // 
            // colCccd
            // 
            colCccd.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colCccd.DataPropertyName = "Cccd";
            colCccd.HeaderText = "CCCD";
            colCccd.Name = "colCccd";
            colCccd.ReadOnly = true;
            // 
            // footerPanel
            // 
            footerPanel.Controls.Add(btnPreviousPage);
            footerPanel.Controls.Add(lblPageInfo);
            footerPanel.Controls.Add(btnNextPage);
            footerPanel.Dock = DockStyle.Bottom;
            footerPanel.Location = new Point(0, 469);
            footerPanel.Name = "footerPanel";
            footerPanel.Size = new Size(884, 42);
            footerPanel.TabIndex = 2;
            // 
            // btnPreviousPage
            // 
            btnPreviousPage.Location = new Point(326, 8);
            btnPreviousPage.Name = "btnPreviousPage";
            btnPreviousPage.Size = new Size(90, 26);
            btnPreviousPage.TabIndex = 0;
            btnPreviousPage.Text = "< Previous";
            btnPreviousPage.UseVisualStyleBackColor = true;
            btnPreviousPage.Click += BtnPreviousPage_Click;
            // 
            // lblPageInfo
            // 
            lblPageInfo.Location = new Point(422, 12);
            lblPageInfo.Name = "lblPageInfo";
            lblPageInfo.Size = new Size(120, 18);
            lblPageInfo.TabIndex = 1;
            lblPageInfo.Text = "Page 1 / 1";
            lblPageInfo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnNextPage
            // 
            btnNextPage.Location = new Point(548, 8);
            btnNextPage.Name = "btnNextPage";
            btnNextPage.Size = new Size(90, 26);
            btnNextPage.TabIndex = 2;
            btnNextPage.Text = "Next >";
            btnNextPage.UseVisualStyleBackColor = true;
            btnNextPage.Click += BtnNextPage_Click;
            // 
            // PatientListView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 511);
            Controls.Add(dgvPatients);
            Controls.Add(footerPanel);
            Controls.Add(headerPanel);
            Name = "PatientListView";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Patients";
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPatients).EndInit();
            footerPanel.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
