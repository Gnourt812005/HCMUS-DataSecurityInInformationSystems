namespace oracle_winform.Forms.MedicalRecord
{
    partial class MedicalRecordCreateView
    {
        private System.ComponentModel.IContainer components = null;
        
        private Label lblMaBn;
        private Label lblNgay;
        private Label lblMaBs;
        private Label lblMaKhoa;
        private Label lblChanDoan;
        private Label lblDieuTri;
        private Label lblKetLuan;

        private TextBox txtMaBn;
        private DateTimePicker dtpNgay;
        private TextBox txtMaBs;
        private TextBox txtMaKhoa;
        private TextBox txtChanDoan;
        private TextBox txtDieuTri;
        private TextBox txtKetLuan;

        private Button btnSave;
        private Button btnCancel;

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
            lblMaBn = new Label();
            lblNgay = new Label();
            lblMaBs = new Label();
            lblMaKhoa = new Label();
            lblChanDoan = new Label();
            lblDieuTri = new Label();
            lblKetLuan = new Label();

            txtMaBn = new TextBox();
            dtpNgay = new DateTimePicker();
            txtMaBs = new TextBox();
            txtMaKhoa = new TextBox();
            txtChanDoan = new TextBox();
            txtDieuTri = new TextBox();
            txtKetLuan = new TextBox();

            btnSave = new Button();
            btnCancel = new Button();
            SuspendLayout();
            
            // Labels
            lblMaBn.AutoSize = true; lblMaBn.Location = new Point(24, 30); lblMaBn.Text = "Mã BN:";
            lblNgay.AutoSize = true; lblNgay.Location = new Point(24, 70); lblNgay.Text = "Ngày:";
            lblMaBs.AutoSize = true; lblMaBs.Location = new Point(24, 110); lblMaBs.Text = "Mã BS:";
            lblMaKhoa.AutoSize = true; lblMaKhoa.Location = new Point(24, 150); lblMaKhoa.Text = "Mã Khoa:";
            lblChanDoan.AutoSize = true; lblChanDoan.Location = new Point(24, 190); lblChanDoan.Text = "Chẩn đoán:";
            lblDieuTri.AutoSize = true; lblDieuTri.Location = new Point(24, 255); lblDieuTri.Text = "Điều trị:";
            lblKetLuan.AutoSize = true; lblKetLuan.Location = new Point(24, 320); lblKetLuan.Text = "Kết luận:";

            // Inputs
            txtMaBn.Location = new Point(120, 26); txtMaBn.Size = new Size(180, 23);
            dtpNgay.Location = new Point(120, 66); dtpNgay.Size = new Size(180, 23); dtpNgay.Format = DateTimePickerFormat.Short;
            txtMaBs.Location = new Point(120, 106); txtMaBs.Size = new Size(180, 23);
            txtMaKhoa.Location = new Point(120, 146); txtMaKhoa.Size = new Size(180, 23);

            txtChanDoan.Location = new Point(120, 186); txtChanDoan.Size = new Size(400, 55); txtChanDoan.Multiline = true; txtChanDoan.ScrollBars = ScrollBars.Vertical;
            txtDieuTri.Location = new Point(120, 251); txtDieuTri.Size = new Size(400, 55); txtDieuTri.Multiline = true; txtDieuTri.ScrollBars = ScrollBars.Vertical;
            txtKetLuan.Location = new Point(120, 316); txtKetLuan.Size = new Size(400, 55); txtKetLuan.Multiline = true; txtKetLuan.ScrollBars = ScrollBars.Vertical;

            // Buttons
            btnSave.Location = new Point(340, 390); btnSave.Size = new Size(80, 28); btnSave.Text = "Lưu"; btnSave.Click += BtnSave_Click;
            btnCancel.Location = new Point(440, 390); btnCancel.Size = new Size(80, 28); btnCancel.Text = "Hủy"; btnCancel.Click += BtnCancel_Click;

            // Form
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(550, 440);
            Controls.Add(btnCancel); Controls.Add(btnSave);
            Controls.Add(txtKetLuan); Controls.Add(txtDieuTri); Controls.Add(txtChanDoan);
            Controls.Add(txtMaKhoa); Controls.Add(txtMaBs); Controls.Add(dtpNgay); Controls.Add(txtMaBn);
            Controls.Add(lblKetLuan); Controls.Add(lblDieuTri); Controls.Add(lblChanDoan);
            Controls.Add(lblMaKhoa); Controls.Add(lblMaBs); Controls.Add(lblNgay); Controls.Add(lblMaBn);
            
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "MedicalRecordCreateView";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Tạo hồ sơ bệnh án";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}