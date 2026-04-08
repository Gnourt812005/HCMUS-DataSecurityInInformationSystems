namespace oracle_winform.Forms.MedicalRecord
{
    partial class MedicalRecordDetailView
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblHeader;

        private TabControl tabControl;
        private TabPage tabGeneral;
        private TabPage tabServices;
        private TabPage tabPrescriptions;

        private Label lblMaHsba;
        private Label lblMaBn;
        private Label lblNgay;
        private Label lblMaBs;
        private Label lblMaKhoa;
        private Label lblChanDoan;
        private Label lblDieuTri;
        private Label lblKetLuan;

        private Label lblMaHsbaValue;
        private Label lblMaBnValue;
        private Label lblNgayValue;
        private Label lblMaBsValue;
        private Label lblMaKhoaValue;

        private TextBox txtChanDoan;
        private TextBox txtDieuTri;
        private TextBox txtKetLuan;

        private Button btnUpdateGeneral;

        private DataGridView dgvServices;
        private DataGridViewTextBoxColumn colLoaiDv;
        private DataGridViewTextBoxColumn colNgayDv;
        private DataGridViewTextBoxColumn colMaKtv;
        private DataGridViewTextBoxColumn colKetQua;

        private DataGridView dgvPrescriptions;
        private DataGridViewTextBoxColumn colNgayDt;
        private DataGridViewTextBoxColumn colTenThuoc;
        private DataGridViewTextBoxColumn colLieuDung;

        private Panel pnlPrescriptionButtons;
        private Button btnAddPrescription;
        private Button btnEditPrescription;
        private Button btnDeletePrescription;

        private Button btnClose;
        private Panel pnlServiceButtons;
        private Button btnAddService;
        private Button btnDeleteService;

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
            lblHeader = new Label();

            tabControl = new TabControl();
            tabGeneral = new TabPage();
            tabServices = new TabPage();
            tabPrescriptions = new TabPage();

            lblMaHsba = new Label();
            lblMaBn = new Label();
            lblNgay = new Label();
            lblMaBs = new Label();
            lblMaKhoa = new Label();
            lblChanDoan = new Label();
            lblDieuTri = new Label();
            lblKetLuan = new Label();

            lblMaHsbaValue = new Label();
            lblMaBnValue = new Label();
            lblNgayValue = new Label();
            lblMaBsValue = new Label();
            lblMaKhoaValue = new Label();

            txtChanDoan = new TextBox();
            txtDieuTri = new TextBox();
            txtKetLuan = new TextBox();

            btnUpdateGeneral = new Button();

            dgvServices = new DataGridView();
            colLoaiDv = new DataGridViewTextBoxColumn();
            colNgayDv = new DataGridViewTextBoxColumn();
            colMaKtv = new DataGridViewTextBoxColumn();
            colKetQua = new DataGridViewTextBoxColumn();

            dgvPrescriptions = new DataGridView();
            colNgayDt = new DataGridViewTextBoxColumn();
            colTenThuoc = new DataGridViewTextBoxColumn();
            colLieuDung = new DataGridViewTextBoxColumn();

            pnlPrescriptionButtons = new Panel();
            btnAddPrescription = new Button();
            btnEditPrescription = new Button();
            btnDeletePrescription = new Button();

            btnClose = new Button();
            pnlServiceButtons = new Panel();
            btnAddService = new Button();
            btnDeleteService = new Button();

            tabControl.SuspendLayout();
            tabGeneral.SuspendLayout();
            tabServices.SuspendLayout();
            tabPrescriptions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(dgvServices)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(dgvPrescriptions)).BeginInit();
            SuspendLayout();

            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblHeader.Location = new Point(20, 15);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(181, 21);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "Chi tiết hồ sơ bệnh án";

            // 
            // tabControl
            // 
            tabControl.Controls.Add(tabGeneral);
            tabControl.Controls.Add(tabServices);
            tabControl.Controls.Add(tabPrescriptions);
            tabControl.Location = new Point(20, 50);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(540, 420);
            tabControl.TabIndex = 1;

            // 
            // tabGeneral
            // 
            tabGeneral.Controls.Add(lblMaHsba); tabGeneral.Controls.Add(lblMaHsbaValue);
            tabGeneral.Controls.Add(lblMaBn); tabGeneral.Controls.Add(lblMaBnValue);
            tabGeneral.Controls.Add(lblNgay); tabGeneral.Controls.Add(lblNgayValue);
            tabGeneral.Controls.Add(lblMaBs); tabGeneral.Controls.Add(lblMaBsValue);
            tabGeneral.Controls.Add(lblMaKhoa); tabGeneral.Controls.Add(lblMaKhoaValue);
            tabGeneral.Controls.Add(lblChanDoan); tabGeneral.Controls.Add(txtChanDoan);
            tabGeneral.Controls.Add(lblDieuTri); tabGeneral.Controls.Add(txtDieuTri);
            tabGeneral.Controls.Add(lblKetLuan); tabGeneral.Controls.Add(txtKetLuan);
            tabGeneral.Controls.Add(btnUpdateGeneral);
            tabGeneral.Location = new Point(4, 24);
            tabGeneral.Name = "tabGeneral";
            tabGeneral.Padding = new Padding(3);
            tabGeneral.Size = new Size(532, 392);
            tabGeneral.TabIndex = 0;
            tabGeneral.Text = "Thông tin chung";
            tabGeneral.UseVisualStyleBackColor = true;

            // static labels
            lblMaHsba.AutoSize = true; lblMaHsba.Location = new Point(15, 20); lblMaHsba.Text = "Mã HSBA:";
            lblMaBn.AutoSize = true; lblMaBn.Location = new Point(15, 48); lblMaBn.Text = "Mã BN:";
            lblNgay.AutoSize = true; lblNgay.Location = new Point(15, 76); lblNgay.Text = "Ngày:";
            lblMaBs.AutoSize = true; lblMaBs.Location = new Point(15, 104); lblMaBs.Text = "Mã BS:";
            lblMaKhoa.AutoSize = true; lblMaKhoa.Location = new Point(15, 132); lblMaKhoa.Text = "Mã Khoa:";
            lblChanDoan.AutoSize = true; lblChanDoan.Location = new Point(15, 168); lblChanDoan.Text = "Chẩn đoán:";
            lblDieuTri.AutoSize = true; lblDieuTri.Location = new Point(15, 233); lblDieuTri.Text = "Điều trị:";
            lblKetLuan.AutoSize = true; lblKetLuan.Location = new Point(15, 298); lblKetLuan.Text = "Kết luận:";

            // value labels
            lblMaHsbaValue.AutoSize = true; lblMaHsbaValue.Location = new Point(111, 20);
            lblMaBnValue.AutoSize = true; lblMaBnValue.Location = new Point(111, 48);
            lblNgayValue.AutoSize = true; lblNgayValue.Location = new Point(111, 76);
            lblMaBsValue.AutoSize = true; lblMaBsValue.Location = new Point(111, 104);
            lblMaKhoaValue.AutoSize = true; lblMaKhoaValue.Location = new Point(111, 132);

            // text boxes
            txtChanDoan.Location = new Point(111, 164);
            txtChanDoan.Multiline = true;
            txtChanDoan.ReadOnly = false;
            txtChanDoan.ScrollBars = ScrollBars.Vertical;
            txtChanDoan.Size = new Size(400, 55);

            txtDieuTri.Location = new Point(111, 229);
            txtDieuTri.Multiline = true;
            txtDieuTri.ReadOnly = false;
            txtDieuTri.ScrollBars = ScrollBars.Vertical;
            txtDieuTri.Size = new Size(400, 55);

            txtKetLuan.Location = new Point(111, 294);
            txtKetLuan.Multiline = true;
            txtKetLuan.ReadOnly = false;
            txtKetLuan.ScrollBars = ScrollBars.Vertical;
            txtKetLuan.Size = new Size(400, 55);

            // btnUpdateGeneral
            btnUpdateGeneral.Location = new Point(411, 355);
            btnUpdateGeneral.Name = "btnUpdateGeneral";
            btnUpdateGeneral.Size = new Size(100, 30);
            btnUpdateGeneral.TabIndex = 2;
            btnUpdateGeneral.Text = "Cập nhật";
            btnUpdateGeneral.UseVisualStyleBackColor = true;
            btnUpdateGeneral.Click += BtnUpdateGeneral_Click;

            // 
            // tabServices
            // 
            tabServices.Controls.Add(dgvServices);
            tabServices.Controls.Add(pnlServiceButtons);
            tabServices.Location = new Point(4, 24);
            tabServices.Name = "tabServices";
            tabServices.Padding = new Padding(3);
            tabServices.Size = new Size(532, 392);
            tabServices.TabIndex = 1;
            tabServices.Text = "Dịch vụ";
            tabServices.UseVisualStyleBackColor = true;

            // pnlServiceButtons
            pnlServiceButtons.Dock = DockStyle.Bottom;
            pnlServiceButtons.Location = new Point(3, 349);
            pnlServiceButtons.Name = "pnlServiceButtons";
            pnlServiceButtons.Size = new Size(526, 40);
            pnlServiceButtons.TabIndex = 3;
            pnlServiceButtons.Controls.Add(btnAddService);
            pnlServiceButtons.Controls.Add(btnDeleteService);

            // btnAddService
            btnAddService.Location = new Point(10, 5);
            btnAddService.Name = "btnAddService";
            btnAddService.Size = new Size(80, 30);
            btnAddService.TabIndex = 0;
            btnAddService.Text = "Thêm";
            btnAddService.UseVisualStyleBackColor = true;
            btnAddService.Click += btnAddService_Click;

            // btnDeleteService
            btnDeleteService.Location = new Point(100, 5);
            btnDeleteService.Name = "btnDeleteService";
            btnDeleteService.Size = new Size(80, 30);
            btnDeleteService.TabIndex = 1;
            btnDeleteService.Text = "Xóa";
            btnDeleteService.UseVisualStyleBackColor = true;
            btnDeleteService.Click += btnDeleteService_Click;

            // dgvServices
            dgvServices.AllowUserToAddRows = false;
            dgvServices.AllowUserToDeleteRows = false;
            dgvServices.AutoGenerateColumns = false;
            dgvServices.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvServices.Columns.AddRange(new DataGridViewColumn[] { colLoaiDv, colNgayDv, colMaKtv, colKetQua });
            dgvServices.Dock = DockStyle.Fill;
            dgvServices.Location = new Point(3, 3);
            dgvServices.Name = "dgvServices";
            dgvServices.ReadOnly = true;
            dgvServices.RowHeadersVisible = false;
            dgvServices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvServices.Size = new Size(526, 386);

            colLoaiDv.DataPropertyName = "LoaiDv"; colLoaiDv.HeaderText = "Loại DV"; colLoaiDv.Width = 120;
            colNgayDv.DataPropertyName = "NgayDv"; colNgayDv.HeaderText = "Ngày DV"; colNgayDv.Width = 100; colNgayDv.DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" };
            colMaKtv.DataPropertyName = "MaKtv"; colMaKtv.HeaderText = "Mã KTV"; colMaKtv.Width = 80;
            colKetQua.DataPropertyName = "KetQua"; colKetQua.HeaderText = "Kết quả"; colKetQua.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            // 
            // tabPrescriptions
            // 
            tabPrescriptions.Controls.Add(dgvPrescriptions);
            tabPrescriptions.Controls.Add(pnlPrescriptionButtons);
            tabPrescriptions.Location = new Point(4, 24);
            tabPrescriptions.Name = "tabPrescriptions";
            tabPrescriptions.Padding = new Padding(3);
            tabPrescriptions.Size = new Size(532, 392);
            tabPrescriptions.TabIndex = 2;
            tabPrescriptions.Text = "Đơn thuốc";
            tabPrescriptions.UseVisualStyleBackColor = true;

            // pnlPrescriptionButtons
            pnlPrescriptionButtons.Dock = DockStyle.Bottom;
            pnlPrescriptionButtons.Location = new Point(3, 349);
            pnlPrescriptionButtons.Name = "pnlPrescriptionButtons";
            pnlPrescriptionButtons.Size = new Size(526, 40);
            pnlPrescriptionButtons.TabIndex = 4;
            pnlPrescriptionButtons.Controls.Add(btnAddPrescription);
            pnlPrescriptionButtons.Controls.Add(btnEditPrescription);
            pnlPrescriptionButtons.Controls.Add(btnDeletePrescription);

            // btnAddPrescription
            btnAddPrescription.Location = new Point(10, 5);
            btnAddPrescription.Name = "btnAddPrescription";
            btnAddPrescription.Size = new Size(80, 30);
            btnAddPrescription.TabIndex = 0;
            btnAddPrescription.Text = "Thêm";
            btnAddPrescription.UseVisualStyleBackColor = true;
            btnAddPrescription.Click += btnAddPrescription_Click;

            // btnEditPrescription
            btnEditPrescription.Location = new Point(100, 5);
            btnEditPrescription.Name = "btnEditPrescription";
            btnEditPrescription.Size = new Size(80, 30);
            btnEditPrescription.TabIndex = 1;
            btnEditPrescription.Text = "Sửa";
            btnEditPrescription.UseVisualStyleBackColor = true;
            btnEditPrescription.Click += btnEditPrescription_Click;

            // btnDeletePrescription
            btnDeletePrescription.Location = new Point(190, 5);
            btnDeletePrescription.Name = "btnDeletePrescription";
            btnDeletePrescription.Size = new Size(80, 30);
            btnDeletePrescription.TabIndex = 2;
            btnDeletePrescription.Text = "Xóa";
            btnDeletePrescription.UseVisualStyleBackColor = true;
            btnDeletePrescription.Click += btnDeletePrescription_Click;

            // dgvPrescriptions
            dgvPrescriptions.AllowUserToAddRows = false;
            dgvPrescriptions.AllowUserToDeleteRows = false;
            dgvPrescriptions.AutoGenerateColumns = false;
            dgvPrescriptions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPrescriptions.Columns.AddRange(new DataGridViewColumn[] { colNgayDt, colTenThuoc, colLieuDung });
            dgvPrescriptions.Dock = DockStyle.Fill;
            dgvPrescriptions.Location = new Point(3, 3);
            dgvPrescriptions.Name = "dgvPrescriptions";
            dgvPrescriptions.ReadOnly = true;
            dgvPrescriptions.RowHeadersVisible = false;
            dgvPrescriptions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPrescriptions.Size = new Size(526, 386);

            colNgayDt.DataPropertyName = "NgayDt"; colNgayDt.HeaderText = "Ngày ĐT"; colNgayDt.Width = 100; colNgayDt.DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" };
            colTenThuoc.DataPropertyName = "TenThuoc"; colTenThuoc.HeaderText = "Tên thuốc"; colTenThuoc.Width = 150;
            colLieuDung.DataPropertyName = "LieuDung"; colLieuDung.HeaderText = "Liều dùng"; colLieuDung.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            // 
            // btnClose
            // 
            btnClose.Location = new Point(480, 485);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(80, 30);
            btnClose.TabIndex = 99;
            btnClose.Text = "Đóng";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += BtnClose_Click;

            // 
            // MedicalRecordDetailView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(580, 530);
            Controls.Add(lblHeader);
            Controls.Add(tabControl);
            Controls.Add(btnClose);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "MedicalRecordDetailView";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Chi tiết hồ sơ bệnh án";

            tabControl.ResumeLayout(false);
            tabGeneral.ResumeLayout(false);
            tabGeneral.PerformLayout();
            tabServices.ResumeLayout(false);
            tabPrescriptions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(dgvServices)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(dgvPrescriptions)).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}