namespace oracle_winform.Forms.Patient
{
    partial class PatientDetailView
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblHeader;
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

        private Label lblMaBnValue;
        private TextBox txtTenBn;
        private ComboBox cmbPhai;
        private DateTimePicker dtpNgaySinh;
        private TextBox txtCccd;
        private TextBox txtSoNha;
        private TextBox txtTenDuong;
        private TextBox txtQuanHuyen;
        private TextBox txtTinhTp;

        private TextBox txtTienSuBenh;
        private TextBox txtTienSuBenhGd;
        private TextBox txtDiUngThuoc;
        private Button btnEdit;
        private Button btnSave;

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
            lblMaBnValue = new Label();
            txtTenBn = new TextBox();
            cmbPhai = new ComboBox();
            dtpNgaySinh = new DateTimePicker();
            txtCccd = new TextBox();
            txtSoNha = new TextBox();
            txtTenDuong = new TextBox();
            txtQuanHuyen = new TextBox();
            txtTinhTp = new TextBox();
            txtTienSuBenh = new TextBox();
            txtTienSuBenhGd = new TextBox();
            txtDiUngThuoc = new TextBox();
            btnEdit = new Button();
            btnSave = new Button();
            SuspendLayout();
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblHeader.Location = new Point(20, 15);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(139, 21);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "Thông tin cơ bản";
            // 
            // lblMaBn
            // 
            lblMaBn.AutoSize = true;
            lblMaBn.Location = new Point(24, 50);
            lblMaBn.Name = "lblMaBn";
            lblMaBn.Size = new Size(27, 15);
            lblMaBn.TabIndex = 1;
            lblMaBn.Text = "Mã:";
            // 
            // lblTenBn
            // 
            lblTenBn.AutoSize = true;
            lblTenBn.Location = new Point(24, 78);
            lblTenBn.Name = "lblTenBn";
            lblTenBn.Size = new Size(32, 15);
            lblTenBn.TabIndex = 3;
            lblTenBn.Text = "TÊN:";
            // 
            // lblPhai
            // 
            lblPhai.AutoSize = true;
            lblPhai.Location = new Point(24, 106);
            lblPhai.Name = "lblPhai";
            lblPhai.Size = new Size(33, 15);
            lblPhai.TabIndex = 5;
            lblPhai.Text = "Phái:";
            // 
            // lblNgaySinh
            // 
            lblNgaySinh.AutoSize = true;
            lblNgaySinh.Location = new Point(24, 134);
            lblNgaySinh.Name = "lblNgaySinh";
            lblNgaySinh.Size = new Size(63, 15);
            lblNgaySinh.TabIndex = 7;
            lblNgaySinh.Text = "Ngày sinh:";
            // 
            // lblCccd
            // 
            lblCccd.AutoSize = true;
            lblCccd.Location = new Point(24, 162);
            lblCccd.Name = "lblCccd";
            lblCccd.Size = new Size(42, 15);
            lblCccd.TabIndex = 9;
            lblCccd.Text = "CCCD:";
            // 
            // lblSoNha
            // 
            lblSoNha.AutoSize = true;
            lblSoNha.Location = new Point(24, 190);
            lblSoNha.Name = "lblSoNha";
            lblSoNha.Size = new Size(46, 15);
            lblSoNha.TabIndex = 11;
            lblSoNha.Text = "Số nhà:";
            // 
            // lblTenDuong
            // 
            lblTenDuong.AutoSize = true;
            lblTenDuong.Location = new Point(24, 218);
            lblTenDuong.Name = "lblTenDuong";
            lblTenDuong.Size = new Size(46, 15);
            lblTenDuong.TabIndex = 13;
            lblTenDuong.Text = "Đường:";
            // 
            // lblQuanHuyen
            // 
            lblQuanHuyen.AutoSize = true;
            lblQuanHuyen.Location = new Point(24, 246);
            lblQuanHuyen.Name = "lblQuanHuyen";
            lblQuanHuyen.Size = new Size(75, 15);
            lblQuanHuyen.TabIndex = 15;
            lblQuanHuyen.Text = "quận/huyện:";
            // 
            // lblTinhTp
            // 
            lblTinhTp.AutoSize = true;
            lblTinhTp.Location = new Point(24, 274);
            lblTinhTp.Name = "lblTinhTp";
            lblTinhTp.Size = new Size(53, 15);
            lblTinhTp.TabIndex = 17;
            lblTinhTp.Text = "Tỉnh/TP:";
            // 
            // lblTienSuBenh
            // 
            lblTienSuBenh.AutoSize = true;
            lblTienSuBenh.Location = new Point(24, 310);
            lblTienSuBenh.Name = "lblTienSuBenh";
            lblTienSuBenh.Size = new Size(78, 15);
            lblTienSuBenh.TabIndex = 19;
            lblTienSuBenh.Text = "Tiền sử bệnh:";
            // 
            // lblTienSuBenhGd
            // 
            lblTienSuBenhGd.AutoSize = true;
            lblTienSuBenhGd.Location = new Point(24, 375);
            lblTienSuBenhGd.Name = "lblTienSuBenhGd";
            lblTienSuBenhGd.Size = new Size(97, 15);
            lblTienSuBenhGd.TabIndex = 21;
            lblTienSuBenhGd.Text = "Tiền sử bệnh GĐ:";
            // 
            // lblDiUngThuoc
            // 
            lblDiUngThuoc.AutoSize = true;
            lblDiUngThuoc.Location = new Point(24, 440);
            lblDiUngThuoc.Name = "lblDiUngThuoc";
            lblDiUngThuoc.Size = new Size(79, 15);
            lblDiUngThuoc.TabIndex = 23;
            lblDiUngThuoc.Text = "Dị ứng thuốc:";
            // 
            // lblMaBnValue
            // 
            lblMaBnValue.AutoSize = true;
            lblMaBnValue.Location = new Point(150, 50);
            lblMaBnValue.Name = "lblMaBnValue";
            lblMaBnValue.Size = new Size(0, 15);
            lblMaBnValue.TabIndex = 2;
            // 
            // txtTenBn
            // 
            txtTenBn.Location = new Point(150, 74);
            txtTenBn.Name = "txtTenBn";
            txtTenBn.ReadOnly = true;
            txtTenBn.Size = new Size(430, 23);
            txtTenBn.TabIndex = 4;
            // 
            // cmbPhai
            // 
            cmbPhai.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPhai.Enabled = false;
            cmbPhai.FormattingEnabled = true;
            cmbPhai.Items.AddRange(new object[] { "Nam", "Nữ" });
            cmbPhai.Location = new Point(150, 102);
            cmbPhai.Name = "cmbPhai";
            cmbPhai.Size = new Size(120, 23);
            cmbPhai.TabIndex = 6;
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Enabled = false;
            dtpNgaySinh.Format = DateTimePickerFormat.Short;
            dtpNgaySinh.Location = new Point(150, 130);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(120, 23);
            dtpNgaySinh.TabIndex = 8;
            // 
            // txtCccd
            // 
            txtCccd.Location = new Point(150, 158);
            txtCccd.Name = "txtCccd";
            txtCccd.ReadOnly = true;
            txtCccd.Size = new Size(430, 23);
            txtCccd.TabIndex = 10;
            // 
            // txtSoNha
            // 
            txtSoNha.Location = new Point(150, 186);
            txtSoNha.Name = "txtSoNha";
            txtSoNha.ReadOnly = true;
            txtSoNha.Size = new Size(430, 23);
            txtSoNha.TabIndex = 12;
            // 
            // txtTenDuong
            // 
            txtTenDuong.Location = new Point(150, 214);
            txtTenDuong.Name = "txtTenDuong";
            txtTenDuong.ReadOnly = true;
            txtTenDuong.Size = new Size(430, 23);
            txtTenDuong.TabIndex = 14;
            // 
            // txtQuanHuyen
            // 
            txtQuanHuyen.Location = new Point(150, 242);
            txtQuanHuyen.Name = "txtQuanHuyen";
            txtQuanHuyen.ReadOnly = true;
            txtQuanHuyen.Size = new Size(430, 23);
            txtQuanHuyen.TabIndex = 16;
            // 
            // txtTinhTp
            // 
            txtTinhTp.Location = new Point(150, 270);
            txtTinhTp.Name = "txtTinhTp";
            txtTinhTp.ReadOnly = true;
            txtTinhTp.Size = new Size(430, 23);
            txtTinhTp.TabIndex = 18;
            // 
            // txtTienSuBenh
            // 
            txtTienSuBenh.Location = new Point(150, 306);
            txtTienSuBenh.Multiline = true;
            txtTienSuBenh.Name = "txtTienSuBenh";
            txtTienSuBenh.ReadOnly = true;
            txtTienSuBenh.ScrollBars = ScrollBars.Vertical;
            txtTienSuBenh.Size = new Size(430, 55);
            txtTienSuBenh.TabIndex = 20;
            // 
            // txtTienSuBenhGd
            // 
            txtTienSuBenhGd.Location = new Point(150, 371);
            txtTienSuBenhGd.Multiline = true;
            txtTienSuBenhGd.Name = "txtTienSuBenhGd";
            txtTienSuBenhGd.ReadOnly = true;
            txtTienSuBenhGd.ScrollBars = ScrollBars.Vertical;
            txtTienSuBenhGd.Size = new Size(430, 55);
            txtTienSuBenhGd.TabIndex = 22;
            // 
            // txtDiUngThuoc
            // 
            txtDiUngThuoc.Location = new Point(150, 436);
            txtDiUngThuoc.Multiline = true;
            txtDiUngThuoc.Name = "txtDiUngThuoc";
            txtDiUngThuoc.ReadOnly = true;
            txtDiUngThuoc.ScrollBars = ScrollBars.Vertical;
            txtDiUngThuoc.Size = new Size(430, 55);
            txtDiUngThuoc.TabIndex = 24;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.FromArgb(0, 102, 204);
            btnEdit.ForeColor = Color.White;
            btnEdit.Location = new Point(500, 15);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(80, 30);
            btnEdit.TabIndex = 98;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += BtnEdit_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(40, 167, 69);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(424, 15);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(70, 30);
            btnSave.TabIndex = 97;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Visible = false;
            btnSave.Click += BtnSave_Click;
            // 
            // PatientDetailView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(610, 550);
            Controls.Add(lblHeader);
            Controls.Add(lblMaBn);
            Controls.Add(lblMaBnValue);
            Controls.Add(lblTenBn);
            Controls.Add(txtTenBn);
            Controls.Add(lblPhai);
            Controls.Add(cmbPhai);
            Controls.Add(lblNgaySinh);
            Controls.Add(dtpNgaySinh);
            Controls.Add(lblCccd);
            Controls.Add(txtCccd);
            Controls.Add(lblSoNha);
            Controls.Add(lblTenDuong);
            Controls.Add(lblQuanHuyen);
            Controls.Add(lblTinhTp);
            Controls.Add(lblTienSuBenh);
            Controls.Add(txtTienSuBenh);
            Controls.Add(lblTienSuBenhGd);
            Controls.Add(txtTienSuBenhGd);
            Controls.Add(lblDiUngThuoc);
            Controls.Add(txtDiUngThuoc);
            Controls.Add(txtSoNha);
            Controls.Add(txtTenDuong);
            Controls.Add(txtQuanHuyen);
            Controls.Add(txtTinhTp);
            Controls.Add(btnEdit);
            Controls.Add(btnSave);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "PatientDetailView";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Chi tiết bệnh nhân";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
