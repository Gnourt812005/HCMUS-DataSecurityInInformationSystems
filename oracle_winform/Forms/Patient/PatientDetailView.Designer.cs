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
        private Label lblTenBnValue;
        private Label lblPhaiValue;
        private Label lblNgaySinhValue;
        private Label lblCccdValue;
        private Label lblSoNhaValue;
        private Label lblTenDuongValue;
        private Label lblQuanHuyenValue;
        private Label lblTinhTpValue;

        private TextBox txtTienSuBenh;
        private TextBox txtTienSuBenhGd;
        private TextBox txtDiUngThuoc;
        private Button btnClose;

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
            lblTenBnValue = new Label();
            lblPhaiValue = new Label();
            lblNgaySinhValue = new Label();
            lblCccdValue = new Label();
            lblSoNhaValue = new Label();
            lblTenDuongValue = new Label();
            lblQuanHuyenValue = new Label();
            lblTinhTpValue = new Label();
            txtTienSuBenh = new TextBox();
            txtTienSuBenhGd = new TextBox();
            txtDiUngThuoc = new TextBox();
            btnClose = new Button();
            SuspendLayout();
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblHeader.Location = new Point(20, 15);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(126, 21);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "Thông tin cơ bản";
            // 
            // static labels
            // 
            lblMaBn.AutoSize = true; lblMaBn.Location = new Point(24, 50); lblMaBn.Text = "Mã:";
            lblTenBn.AutoSize = true; lblTenBn.Location = new Point(24, 78); lblTenBn.Text = "TÊN:";
            lblPhai.AutoSize = true; lblPhai.Location = new Point(24, 106); lblPhai.Text = "Phái:";
            lblNgaySinh.AutoSize = true; lblNgaySinh.Location = new Point(24, 134); lblNgaySinh.Text = "Ngày sinh:";
            lblCccd.AutoSize = true; lblCccd.Location = new Point(24, 162); lblCccd.Text = "CCCD:";
            lblSoNha.AutoSize = true; lblSoNha.Location = new Point(24, 190); lblSoNha.Text = "Số nhà:";
            lblTenDuong.AutoSize = true; lblTenDuong.Location = new Point(24, 218); lblTenDuong.Text = "Đường:";
            lblQuanHuyen.AutoSize = true; lblQuanHuyen.Location = new Point(24, 246); lblQuanHuyen.Text = "quận/huyện:";
            lblTinhTp.AutoSize = true; lblTinhTp.Location = new Point(24, 274); lblTinhTp.Text = "Tỉnh/TP:";
            lblTienSuBenh.AutoSize = true; lblTienSuBenh.Location = new Point(24, 310); lblTienSuBenh.Text = "Tiền sử bệnh:";
            lblTienSuBenhGd.AutoSize = true; lblTienSuBenhGd.Location = new Point(24, 375); lblTienSuBenhGd.Text = "Tiền sử bệnh GĐ:";
            lblDiUngThuoc.AutoSize = true; lblDiUngThuoc.Location = new Point(24, 440); lblDiUngThuoc.Text = "Dị ứng thuốc:";
            // 
            // value labels
            // 
            lblMaBnValue.AutoSize = true; lblMaBnValue.Location = new Point(150, 50);
            lblTenBnValue.AutoSize = true; lblTenBnValue.Location = new Point(150, 78);
            lblPhaiValue.AutoSize = true; lblPhaiValue.Location = new Point(150, 106);
            lblNgaySinhValue.AutoSize = true; lblNgaySinhValue.Location = new Point(150, 134);
            lblCccdValue.AutoSize = true; lblCccdValue.Location = new Point(150, 162);
            lblSoNhaValue.AutoSize = true; lblSoNhaValue.Location = new Point(150, 190);
            lblTenDuongValue.AutoSize = true; lblTenDuongValue.Location = new Point(150, 218);
            lblQuanHuyenValue.AutoSize = true; lblQuanHuyenValue.Location = new Point(150, 246);
            lblTinhTpValue.AutoSize = true; lblTinhTpValue.Location = new Point(150, 274);
            // 
            // text boxes
            // 
            txtTienSuBenh.Location = new Point(150, 306);
            txtTienSuBenh.Multiline = true;
            txtTienSuBenh.ReadOnly = true;
            txtTienSuBenh.ScrollBars = ScrollBars.Vertical;
            txtTienSuBenh.Size = new Size(430, 55);

            txtTienSuBenhGd.Location = new Point(150, 371);
            txtTienSuBenhGd.Multiline = true;
            txtTienSuBenhGd.ReadOnly = true;
            txtTienSuBenhGd.ScrollBars = ScrollBars.Vertical;
            txtTienSuBenhGd.Size = new Size(430, 55);

            txtDiUngThuoc.Location = new Point(150, 436);
            txtDiUngThuoc.Multiline = true;
            txtDiUngThuoc.ReadOnly = true;
            txtDiUngThuoc.ScrollBars = ScrollBars.Vertical;
            txtDiUngThuoc.Size = new Size(430, 55);
            // 
            // btnClose
            // 
            btnClose.Location = new Point(500, 505);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(80, 30);
            btnClose.TabIndex = 99;
            btnClose.Text = "Đóng";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += BtnClose_Click;
            // 
            // PatientDetailView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(610, 550);
            Controls.Add(lblHeader);
            Controls.Add(lblMaBn); Controls.Add(lblMaBnValue);
            Controls.Add(lblTenBn); Controls.Add(lblTenBnValue);
            Controls.Add(lblPhai); Controls.Add(lblPhaiValue);
            Controls.Add(lblNgaySinh); Controls.Add(lblNgaySinhValue);
            Controls.Add(lblCccd); Controls.Add(lblCccdValue);
            Controls.Add(lblSoNha); Controls.Add(lblSoNhaValue);
            Controls.Add(lblTenDuong); Controls.Add(lblTenDuongValue);
            Controls.Add(lblQuanHuyen); Controls.Add(lblQuanHuyenValue);
            Controls.Add(lblTinhTp); Controls.Add(lblTinhTpValue);
            Controls.Add(lblTienSuBenh); Controls.Add(txtTienSuBenh);
            Controls.Add(lblTienSuBenhGd); Controls.Add(txtTienSuBenhGd);
            Controls.Add(lblDiUngThuoc); Controls.Add(txtDiUngThuoc);
            Controls.Add(btnClose);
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
