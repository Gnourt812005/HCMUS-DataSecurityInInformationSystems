namespace oracle_winform.Forms.DichVu
{
    partial class DichVuCreateView
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblMaHsba;
        private Label lblLoaiDv;
        private Label lblNgayDv;
        private Label lblMaKtv;
        private Label lblKetQua;
        private TextBox txtMaHsba;
        private TextBox txtLoaiDv;
        private DateTimePicker dtpNgayDv;
        private TextBox txtMaKtv;
        private TextBox txtKetQua;
        private Button btnSave;
        private Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblMaHsba = new Label();
            lblLoaiDv = new Label();
            lblNgayDv = new Label();
            lblMaKtv = new Label();
            lblKetQua = new Label();
            txtMaHsba = new TextBox();
            txtLoaiDv = new TextBox();
            dtpNgayDv = new DateTimePicker();
            txtMaKtv = new TextBox();
            txtKetQua = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            SuspendLayout();

            lblMaHsba.AutoSize = true; lblMaHsba.Location = new Point(24, 28); lblMaHsba.Text = "Mã HSBA:";
            lblLoaiDv.AutoSize = true; lblLoaiDv.Location = new Point(24, 63); lblLoaiDv.Text = "Loại:";
            lblNgayDv.AutoSize = true; lblNgayDv.Location = new Point(24, 98); lblNgayDv.Text = "Ngày:";
            lblMaKtv.AutoSize = true; lblMaKtv.Location = new Point(24, 133); lblMaKtv.Text = "Mã KTV:";
            lblKetQua.AutoSize = true; lblKetQua.Location = new Point(24, 168); lblKetQua.Text = "Kết quả:";

            txtMaHsba.Location = new Point(120, 25); txtMaHsba.Size = new Size(180, 23);
            txtLoaiDv.Location = new Point(120, 60); txtLoaiDv.Size = new Size(280, 23);
            dtpNgayDv.Location = new Point(120, 95); dtpNgayDv.Size = new Size(180, 23); dtpNgayDv.Format = DateTimePickerFormat.Short;
            txtMaKtv.Location = new Point(120, 130); txtMaKtv.Size = new Size(180, 23);
            txtKetQua.Location = new Point(120, 165); txtKetQua.Size = new Size(280, 23);

            btnSave.Location = new Point(234, 215); btnSave.Size = new Size(80, 28); btnSave.Text = "Lưu"; btnSave.Click += BtnSave_Click;
            btnCancel.Location = new Point(320, 215); btnCancel.Size = new Size(80, 28); btnCancel.Text = "Hủy"; btnCancel.Click += BtnCancel_Click;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(430, 265);
            Controls.AddRange(new Control[]
            {
                lblMaHsba, lblLoaiDv, lblNgayDv, lblMaKtv, lblKetQua,
                txtMaHsba, txtLoaiDv, dtpNgayDv, txtMaKtv, txtKetQua,
                btnSave, btnCancel
            });
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "DichVuCreateView";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Tạo dịch vụ";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
