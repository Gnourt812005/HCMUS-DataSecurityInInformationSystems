namespace oracle_winform.Forms.Dialogs
{
    partial class CreateNotificationDialog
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

        private void InitializeComponent()
        {
            lblNoiDung = new Label();
            txtNoiDung = new TextBox();
            lblNgayGio = new Label();
            dtpNgayGio = new DateTimePicker();
            lblDiaDiem = new Label();
            txtDiaDiem = new TextBox();
            grpKhoa = new GroupBox();
            clbKhoa = new CheckedListBox();
            grpCoSo = new GroupBox();
            clbCoSo = new CheckedListBox();
            grpCapBac = new GroupBox();
            rbGiamDoc = new RadioButton();
            rbLanhDao = new RadioButton();
            rbNhanVien = new RadioButton();
            btnCancel = new Button();
            btnConfirm = new Button();
            grpKhoa.SuspendLayout();
            grpCoSo.SuspendLayout();
            grpCapBac.SuspendLayout();
            SuspendLayout();
            // 
            // lblNoiDung
            // 
            lblNoiDung.AutoSize = true;
            lblNoiDung.Location = new Point(12, 15);
            lblNoiDung.Name = "lblNoiDung";
            lblNoiDung.Size = new Size(57, 15);
            lblNoiDung.TabIndex = 0;
            lblNoiDung.Text = "Nội dung";
            // 
            // txtNoiDung
            // 
            txtNoiDung.Location = new Point(12, 33);
            txtNoiDung.Multiline = true;
            txtNoiDung.Name = "txtNoiDung";
            txtNoiDung.ScrollBars = ScrollBars.Vertical;
            txtNoiDung.Size = new Size(612, 95);
            txtNoiDung.TabIndex = 1;
            // 
            // lblNgayGio
            // 
            lblNgayGio.AutoSize = true;
            lblNgayGio.Location = new Point(12, 139);
            lblNgayGio.Name = "lblNgayGio";
            lblNgayGio.Size = new Size(55, 15);
            lblNgayGio.TabIndex = 2;
            lblNgayGio.Text = "Ngày giờ";
            // 
            // dtpNgayGio
            // 
            dtpNgayGio.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpNgayGio.Format = DateTimePickerFormat.Custom;
            dtpNgayGio.Location = new Point(12, 157);
            dtpNgayGio.Name = "dtpNgayGio";
            dtpNgayGio.Size = new Size(200, 23);
            dtpNgayGio.TabIndex = 3;
            // 
            // lblDiaDiem
            // 
            lblDiaDiem.AutoSize = true;
            lblDiaDiem.Location = new Point(236, 139);
            lblDiaDiem.Name = "lblDiaDiem";
            lblDiaDiem.Size = new Size(54, 15);
            lblDiaDiem.TabIndex = 4;
            lblDiaDiem.Text = "Địa điểm";
            // 
            // txtDiaDiem
            // 
            txtDiaDiem.Location = new Point(236, 157);
            txtDiaDiem.Name = "txtDiaDiem";
            txtDiaDiem.Size = new Size(388, 23);
            txtDiaDiem.TabIndex = 5;
            // 
            // grpKhoa
            // 
            grpKhoa.Controls.Add(clbKhoa);
            grpKhoa.Location = new Point(12, 196);
            grpKhoa.Name = "grpKhoa";
            grpKhoa.Size = new Size(196, 83);
            grpKhoa.TabIndex = 6;
            grpKhoa.TabStop = false;
            grpKhoa.Text = "Khoa";
            // 
            // clbKhoa
            // 
            clbKhoa.CheckOnClick = true;
            clbKhoa.Dock = DockStyle.Fill;
            clbKhoa.FormattingEnabled = true;
            clbKhoa.Items.AddRange(new object[] { "Khoa tiêu hóa", "Khoa thần kinh", "Khoa tim mạch" });
            clbKhoa.Location = new Point(3, 19);
            clbKhoa.Name = "clbKhoa";
            clbKhoa.Size = new Size(190, 61);
            clbKhoa.TabIndex = 0;
            // 
            // grpCoSo
            // 
            grpCoSo.Controls.Add(clbCoSo);
            grpCoSo.Location = new Point(220, 196);
            grpCoSo.Name = "grpCoSo";
            grpCoSo.Size = new Size(196, 83);
            grpCoSo.TabIndex = 7;
            grpCoSo.TabStop = false;
            grpCoSo.Text = "Cơ sở";
            // 
            // clbCoSo
            // 
            clbCoSo.CheckOnClick = true;
            clbCoSo.Dock = DockStyle.Fill;
            clbCoSo.FormattingEnabled = true;
            clbCoSo.Items.AddRange(new object[] { "Hồ Chí Minh", "Hải Phòng", "Hà Nội" });
            clbCoSo.Location = new Point(3, 19);
            clbCoSo.Name = "clbCoSo";
            clbCoSo.Size = new Size(190, 61);
            clbCoSo.TabIndex = 0;
            // 
            // grpCapBac
            // 
            grpCapBac.Controls.Add(rbNhanVien);
            grpCapBac.Controls.Add(rbLanhDao);
            grpCapBac.Controls.Add(rbGiamDoc);
            grpCapBac.Location = new Point(428, 196);
            grpCapBac.Name = "grpCapBac";
            grpCapBac.Size = new Size(196, 83);
            grpCapBac.TabIndex = 8;
            grpCapBac.TabStop = false;
            grpCapBac.Text = "Cấp bậc";
            // 
            // rbGiamDoc
            // 
            rbGiamDoc.AutoSize = true;
            rbGiamDoc.Location = new Point(6, 19);
            rbGiamDoc.Name = "rbGiamDoc";
            rbGiamDoc.Size = new Size(98, 19);
            rbGiamDoc.TabIndex = 0;
            rbGiamDoc.TabStop = true;
            rbGiamDoc.Text = "Ban Giám đốc";
            rbGiamDoc.UseVisualStyleBackColor = true;
            // 
            // rbLanhDao
            // 
            rbLanhDao.AutoSize = true;
            rbLanhDao.Location = new Point(6, 39);
            rbLanhDao.Name = "rbLanhDao";
            rbLanhDao.Size = new Size(103, 19);
            rbLanhDao.TabIndex = 1;
            rbLanhDao.TabStop = true;
            rbLanhDao.Text = "Lãnh đạo khoa";
            rbLanhDao.UseVisualStyleBackColor = true;
            // 
            // rbNhanVien
            // 
            rbNhanVien.AutoSize = true;
            rbNhanVien.Location = new Point(6, 59);
            rbNhanVien.Name = "rbNhanVien";
            rbNhanVien.Size = new Size(79, 19);
            rbNhanVien.TabIndex = 2;
            rbNhanVien.TabStop = true;
            rbNhanVien.Text = "Nhân viên";
            rbNhanVien.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(465, 285);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 28);
            btnCancel.TabIndex = 9;
            btnCancel.Text = "Hủy";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += BtnCancel_Click;
            // 
            // btnConfirm
            // 
            btnConfirm.Location = new Point(546, 285);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(75, 28);
            btnConfirm.TabIndex = 10;
            btnConfirm.Text = "Xác nhận";
            btnConfirm.UseVisualStyleBackColor = true;
            btnConfirm.Click += BtnConfirm_Click;
            // 
            // CreateNotificationDialog
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(636, 321);
            Controls.Add(btnConfirm);
            Controls.Add(btnCancel);
            Controls.Add(grpCapBac);
            Controls.Add(grpCoSo);
            Controls.Add(grpKhoa);
            Controls.Add(txtDiaDiem);
            Controls.Add(lblDiaDiem);
            Controls.Add(dtpNgayGio);
            Controls.Add(lblNgayGio);
            Controls.Add(txtNoiDung);
            Controls.Add(lblNoiDung);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CreateNotificationDialog";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Tạo thông báo";
            grpKhoa.ResumeLayout(false);
            grpCoSo.ResumeLayout(false);
            grpCapBac.ResumeLayout(false);
            grpCapBac.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblNoiDung;
        private TextBox txtNoiDung;
        private Label lblNgayGio;
        private DateTimePicker dtpNgayGio;
        private Label lblDiaDiem;
        private TextBox txtDiaDiem;
        private GroupBox grpKhoa;
        private CheckedListBox clbKhoa;
        private GroupBox grpCoSo;
        private CheckedListBox clbCoSo;
        private GroupBox grpCapBac;
        private RadioButton rbNhanVien;
        private RadioButton rbLanhDao;
        private RadioButton rbGiamDoc;
        private Button btnCancel;
        private Button btnConfirm;
    }
}
