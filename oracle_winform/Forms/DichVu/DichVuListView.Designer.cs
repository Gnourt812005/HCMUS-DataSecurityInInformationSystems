namespace oracle_winform.Forms.DichVu
{
    partial class DichVuListView
    {
        private System.ComponentModel.IContainer components = null;
        private Panel headerPanel;
        private Label lblTitle;
        private Button btnCreate;
        private Button btnViewDetail;
        private DataGridView dgvDichVu;
        private Panel footerPanel;
        private Button btnPreviousPage;
        private Label lblPageInfo;
        private Button btnNextPage;
        private DataGridViewTextBoxColumn colMaHsba;
        private DataGridViewTextBoxColumn colLoaiDv;
        private DataGridViewTextBoxColumn colNgayDv;
        private DataGridViewTextBoxColumn colMaKtv;
        private DataGridViewTextBoxColumn colKetQua;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            headerPanel = new Panel();
            lblTitle = new Label();
            btnCreate = new Button();
            btnViewDetail = new Button();
            dgvDichVu = new DataGridView();
            colMaHsba = new DataGridViewTextBoxColumn();
            colLoaiDv = new DataGridViewTextBoxColumn();
            colNgayDv = new DataGridViewTextBoxColumn();
            colMaKtv = new DataGridViewTextBoxColumn();
            colKetQua = new DataGridViewTextBoxColumn();
            footerPanel = new Panel();
            btnPreviousPage = new Button();
            lblPageInfo = new Label();
            btnNextPage = new Button();
            headerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDichVu).BeginInit();
            footerPanel.SuspendLayout();
            SuspendLayout();

            headerPanel.Controls.Add(lblTitle);
            headerPanel.Controls.Add(btnCreate);
            headerPanel.Controls.Add(btnViewDetail);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Size = new Size(980, 56);

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitle.Location = new Point(12, 16);
            lblTitle.Text = "Danh sách dịch vụ";

            btnCreate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCreate.Location = new Point(868, 12);
            btnCreate.Size = new Size(100, 32);
            btnCreate.Text = "Tạo mới";
            btnCreate.Click += BtnCreate_Click;

            btnViewDetail.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnViewDetail.Location = new Point(762, 12);
            btnViewDetail.Size = new Size(100, 32);
            btnViewDetail.Text = "Xem chi tiết";
            btnViewDetail.Click += BtnViewDetail_Click;

            dgvDichVu.AllowUserToAddRows = false;
            dgvDichVu.AllowUserToDeleteRows = false;
            dgvDichVu.AutoGenerateColumns = false;
            dgvDichVu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDichVu.Columns.AddRange(new DataGridViewColumn[] { colMaHsba, colLoaiDv, colNgayDv, colMaKtv, colKetQua });
            dgvDichVu.Dock = DockStyle.Fill;
            dgvDichVu.MultiSelect = false;
            dgvDichVu.ReadOnly = true;
            dgvDichVu.RowHeadersVisible = false;
            dgvDichVu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDichVu.Location = new Point(0, 56);
            dgvDichVu.Size = new Size(980, 462);
            dgvDichVu.CellDoubleClick += DgvDichVu_CellDoubleClick;

            colMaHsba.DataPropertyName = "MaHsba";
            colMaHsba.HeaderText = "Mã HSBA";
            colMaHsba.Width = 90;

            colLoaiDv.DataPropertyName = "LoaiDv";
            colLoaiDv.HeaderText = "Loại DV";
            colLoaiDv.Width = 190;

            colNgayDv.DataPropertyName = "NgayDv";
            colNgayDv.HeaderText = "Ngày";
            colNgayDv.DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" };
            colNgayDv.Width = 120;

            colMaKtv.DataPropertyName = "MaKtv";
            colMaKtv.HeaderText = "Mã KTV";
            colMaKtv.Width = 90;

            colKetQua.DataPropertyName = "KetQua";
            colKetQua.HeaderText = "Kết quả";
            colKetQua.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            footerPanel.Controls.Add(btnPreviousPage);
            footerPanel.Controls.Add(lblPageInfo);
            footerPanel.Controls.Add(btnNextPage);
            footerPanel.Dock = DockStyle.Bottom;
            footerPanel.Size = new Size(980, 42);

            btnPreviousPage.Location = new Point(374, 8);
            btnPreviousPage.Size = new Size(90, 26);
            btnPreviousPage.Text = "< Previous";
            btnPreviousPage.Click += BtnPreviousPage_Click;

            lblPageInfo.Location = new Point(470, 12);
            lblPageInfo.Size = new Size(120, 18);
            lblPageInfo.Text = "Page 1 / 1";
            lblPageInfo.TextAlign = ContentAlignment.MiddleCenter;

            btnNextPage.Location = new Point(596, 8);
            btnNextPage.Size = new Size(90, 26);
            btnNextPage.Text = "Next >";
            btnNextPage.Click += BtnNextPage_Click;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(980, 560);
            Controls.Add(dgvDichVu);
            Controls.Add(footerPanel);
            Controls.Add(headerPanel);
            Name = "DichVuListView";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Dịch vụ";
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDichVu).EndInit();
            footerPanel.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
