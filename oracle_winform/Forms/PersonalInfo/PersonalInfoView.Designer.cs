namespace oracle_winform.Forms.PersonalInfo
{
    partial class PersonalInfoView
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Button btnEdit;
        private Button btnSave;
        private Button btnCancel;

        private GroupBox grpEmployee;
        private Label lblMaNv;
        private Label lblHoTen;
        private Label lblEmpPhai;
        private Label lblEmpNgaySinh;
        private Label lblEmpCccd;
        private Label lblVaiTro;
        private Label lblChuyenKhoa;
        private Label lblSoDt;
        private Label lblQueQuan;
        private TextBox txtMaNv;
        private TextBox txtHoTen;
        private TextBox txtEmpPhai;
        private DateTimePicker dtpEmpNgaySinh;
        private TextBox txtEmpCccd;
        private TextBox txtVaiTro;
        private TextBox txtChuyenKhoa;
        private TextBox txtSoDt;
        private TextBox txtQueQuan;

        private GroupBox grpPatient;
        private Label lblMaBn;
        private Label lblTenBn;
        private Label lblPhai;
        private Label lblNgaySinh;
        private Label lblCccd;
        private Label lblSoNha;
        private Label lblTenDuong;
        private Label lblQuanHuyen;
        private Label lblTinhTp;
        private Label lblTienSuBenh;
        private Label lblTienSuBenhGd;
        private Label lblDiUngThuoc;
        private TextBox txtMaBn;
        private TextBox txtTenBn;
        private TextBox txtPhai;
        private DateTimePicker dtpNgaySinh;
        private TextBox txtCccd;
        private TextBox txtSoNha;
        private TextBox txtTenDuong;
        private TextBox txtQuanHuyen;
        private TextBox txtTinhTp;
        private TextBox txtTienSuBenh;
        private TextBox txtTienSuBenhGd;
        private TextBox txtDiUngThuoc;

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
            lblTitle = new Label();
            btnEdit = new Button();
            btnSave = new Button();
            btnCancel = new Button();

            grpEmployee = new GroupBox();
            lblMaNv = new Label();
            lblHoTen = new Label();
            lblEmpPhai = new Label();
            lblEmpNgaySinh = new Label();
            lblEmpCccd = new Label();
            lblVaiTro = new Label();
            lblChuyenKhoa = new Label();
            lblSoDt = new Label();
            lblQueQuan = new Label();
            txtMaNv = new TextBox();
            txtHoTen = new TextBox();
            txtEmpPhai = new TextBox();
            dtpEmpNgaySinh = new DateTimePicker();
            txtEmpCccd = new TextBox();
            txtVaiTro = new TextBox();
            txtChuyenKhoa = new TextBox();
            txtSoDt = new TextBox();
            txtQueQuan = new TextBox();

            grpPatient = new GroupBox();
            lblMaBn = new Label();
            lblTenBn = new Label();
            lblPhai = new Label();
            lblNgaySinh = new Label();
            lblCccd = new Label();
            lblSoNha = new Label();
            lblTenDuong = new Label();
            lblQuanHuyen = new Label();
            lblTinhTp = new Label();
            lblTienSuBenh = new Label();
            lblTienSuBenhGd = new Label();
            lblDiUngThuoc = new Label();
            txtMaBn = new TextBox();
            txtTenBn = new TextBox();
            txtPhai = new TextBox();
            dtpNgaySinh = new DateTimePicker();
            txtCccd = new TextBox();
            txtSoNha = new TextBox();
            txtTenDuong = new TextBox();
            txtQuanHuyen = new TextBox();
            txtTinhTp = new TextBox();
            txtTienSuBenh = new TextBox();
            txtTienSuBenhGd = new TextBox();
            txtDiUngThuoc = new TextBox();

            grpEmployee.SuspendLayout();
            grpPatient.SuspendLayout();
            SuspendLayout();

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Text = "Thông tin cá nhân";

            btnEdit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEdit.Location = new Point(680, 20);
            btnEdit.Size = new Size(88, 32);
            btnEdit.Text = "Edit";
            btnEdit.Click += BtnEdit_Click;

            btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSave.Location = new Point(586, 20);
            btnSave.Size = new Size(88, 32);
            btnSave.Text = "Save";
            btnSave.Visible = false;
            btnSave.Click += BtnSave_Click;

            btnCancel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCancel.Location = new Point(680, 20);
            btnCancel.Size = new Size(88, 32);
            btnCancel.Text = "Cancel";
            btnCancel.Visible = false;
            btnCancel.Click += BtnCancel_Click;

            // Employee group
            grpEmployee.Location = new Point(20, 70);
            grpEmployee.Size = new Size(748, 330);
            grpEmployee.Text = "Nhân viên";

            lblMaNv.AutoSize = true; lblMaNv.Location = new Point(20, 32); lblMaNv.Text = "Mã NV:";
            lblHoTen.AutoSize = true; lblHoTen.Location = new Point(20, 62); lblHoTen.Text = "Họ tên:";
            lblEmpPhai.AutoSize = true; lblEmpPhai.Location = new Point(20, 92); lblEmpPhai.Text = "Phái:";
            lblEmpNgaySinh.AutoSize = true; lblEmpNgaySinh.Location = new Point(20, 122); lblEmpNgaySinh.Text = "Ngày sinh:";
            lblEmpCccd.AutoSize = true; lblEmpCccd.Location = new Point(20, 152); lblEmpCccd.Text = "CCCD:";
            lblVaiTro.AutoSize = true; lblVaiTro.Location = new Point(20, 182); lblVaiTro.Text = "Vai trò:";
            lblChuyenKhoa.AutoSize = true; lblChuyenKhoa.Location = new Point(20, 212); lblChuyenKhoa.Text = "Chuyên khoa:";
            lblSoDt.AutoSize = true; lblSoDt.Location = new Point(20, 242); lblSoDt.Text = "Số ĐT:";
            lblQueQuan.AutoSize = true; lblQueQuan.Location = new Point(20, 272); lblQueQuan.Text = "Quê quán:";

            txtMaNv.Location = new Point(130, 29); txtMaNv.Size = new Size(220, 23); txtMaNv.ReadOnly = true;
            txtHoTen.Location = new Point(130, 59); txtHoTen.Size = new Size(320, 23);
            txtEmpPhai.Location = new Point(130, 89); txtEmpPhai.Size = new Size(150, 23);
            dtpEmpNgaySinh.Location = new Point(130, 119); dtpEmpNgaySinh.Size = new Size(180, 23); dtpEmpNgaySinh.Format = DateTimePickerFormat.Short;
            txtEmpCccd.Location = new Point(130, 149); txtEmpCccd.Size = new Size(220, 23);
            txtVaiTro.Location = new Point(130, 179); txtVaiTro.Size = new Size(320, 23);
            txtChuyenKhoa.Location = new Point(130, 209); txtChuyenKhoa.Size = new Size(320, 23);
            txtSoDt.Location = new Point(130, 239); txtSoDt.Size = new Size(320, 23);
            txtQueQuan.Location = new Point(130, 269); txtQueQuan.Size = new Size(320, 23);

            grpEmployee.Controls.AddRange(new Control[]
            {
                lblMaNv, lblHoTen, lblEmpPhai, lblEmpNgaySinh, lblEmpCccd, lblVaiTro, lblChuyenKhoa, lblSoDt, lblQueQuan,
                txtMaNv, txtHoTen, txtEmpPhai, dtpEmpNgaySinh, txtEmpCccd, txtVaiTro, txtChuyenKhoa, txtSoDt, txtQueQuan
            });

            // Patient group
            grpPatient.Location = new Point(20, 70);
            grpPatient.Size = new Size(748, 420);
            grpPatient.Text = "Bệnh nhân";

            lblMaBn.AutoSize = true; lblMaBn.Location = new Point(20, 32); lblMaBn.Text = "Mã BN:";
            lblTenBn.AutoSize = true; lblTenBn.Location = new Point(20, 62); lblTenBn.Text = "Tên BN:";
            lblPhai.AutoSize = true; lblPhai.Location = new Point(20, 92); lblPhai.Text = "Phái:";
            lblNgaySinh.AutoSize = true; lblNgaySinh.Location = new Point(20, 122); lblNgaySinh.Text = "Ngày sinh:";
            lblCccd.AutoSize = true; lblCccd.Location = new Point(20, 152); lblCccd.Text = "CCCD:";
            lblSoNha.AutoSize = true; lblSoNha.Location = new Point(20, 182); lblSoNha.Text = "Số nhà:";
            lblTenDuong.AutoSize = true; lblTenDuong.Location = new Point(20, 212); lblTenDuong.Text = "Tên đường:";
            lblQuanHuyen.AutoSize = true; lblQuanHuyen.Location = new Point(20, 242); lblQuanHuyen.Text = "Quận/Huyện:";
            lblTinhTp.AutoSize = true; lblTinhTp.Location = new Point(20, 272); lblTinhTp.Text = "Tỉnh/TP:";
            lblTienSuBenh.AutoSize = true; lblTienSuBenh.Location = new Point(20, 302); lblTienSuBenh.Text = "Tiền sử bệnh:";
            lblTienSuBenhGd.AutoSize = true; lblTienSuBenhGd.Location = new Point(20, 337); lblTienSuBenhGd.Text = "Tiền sử bệnh GĐ:";
            lblDiUngThuoc.AutoSize = true; lblDiUngThuoc.Location = new Point(20, 372); lblDiUngThuoc.Text = "Dị ứng thuốc:";

            txtMaBn.Location = new Point(130, 29); txtMaBn.Size = new Size(220, 23); txtMaBn.ReadOnly = true;
            txtTenBn.Location = new Point(130, 59); txtTenBn.Size = new Size(320, 23);
            txtPhai.Location = new Point(130, 89); txtPhai.Size = new Size(150, 23);
            dtpNgaySinh.Location = new Point(130, 119); dtpNgaySinh.Size = new Size(180, 23); dtpNgaySinh.Format = DateTimePickerFormat.Short;
            txtCccd.Location = new Point(130, 149); txtCccd.Size = new Size(220, 23);
            txtSoNha.Location = new Point(130, 179); txtSoNha.Size = new Size(220, 23);
            txtTenDuong.Location = new Point(130, 209); txtTenDuong.Size = new Size(320, 23);
            txtQuanHuyen.Location = new Point(130, 239); txtQuanHuyen.Size = new Size(320, 23);
            txtTinhTp.Location = new Point(130, 269); txtTinhTp.Size = new Size(320, 23);
            txtTienSuBenh.Location = new Point(130, 299); txtTienSuBenh.Size = new Size(500, 23);
            txtTienSuBenhGd.Location = new Point(130, 334); txtTienSuBenhGd.Size = new Size(500, 23);
            txtDiUngThuoc.Location = new Point(130, 369); txtDiUngThuoc.Size = new Size(500, 23);

            grpPatient.Controls.AddRange(new Control[]
            {
                lblMaBn, lblTenBn, lblPhai, lblNgaySinh, lblCccd, lblSoNha, lblTenDuong, lblQuanHuyen, lblTinhTp,
                lblTienSuBenh, lblTienSuBenhGd, lblDiUngThuoc,
                txtMaBn, txtTenBn, txtPhai, dtpNgaySinh, txtCccd, txtSoNha, txtTenDuong, txtQuanHuyen, txtTinhTp,
                txtTienSuBenh, txtTienSuBenhGd, txtDiUngThuoc
            });

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(790, 520);
            Controls.Add(lblTitle);
            Controls.Add(btnEdit);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Controls.Add(grpEmployee);
            Controls.Add(grpPatient);
            Name = "PersonalInfoView";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Thông tin cá nhân";
            grpEmployee.ResumeLayout(false);
            grpEmployee.PerformLayout();
            grpPatient.ResumeLayout(false);
            grpPatient.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
