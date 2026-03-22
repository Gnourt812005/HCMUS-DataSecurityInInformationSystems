namespace oracle_winform.Forms.DichVu
{
    partial class DichVuDetailView
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblHeader;
        private Label lblMaHsba;
        private Label lblLoaiDv;
        private Label lblNgayDv;
        private Label lblMaKtv;
        private Label lblKetQua;
        private Label lblMaHsbaValue;
        private Label lblLoaiDvValue;
        private Label lblNgayDvValue;
        private Label lblMaKtvValue;
        private TextBox txtKetQua;
        private Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblHeader = new Label();
            lblMaHsba = new Label();
            lblLoaiDv = new Label();
            lblNgayDv = new Label();
            lblMaKtv = new Label();
            lblKetQua = new Label();
            lblMaHsbaValue = new Label();
            lblLoaiDvValue = new Label();
            lblNgayDvValue = new Label();
            lblMaKtvValue = new Label();
            txtKetQua = new TextBox();
            btnClose = new Button();
            SuspendLayout();

            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblHeader.Location = new Point(20, 15);
            lblHeader.Text = "Chi tiết dịch vụ";

            lblMaHsba.AutoSize = true; lblMaHsba.Location = new Point(24, 56); lblMaHsba.Text = "Mã HSBA:";
            lblLoaiDv.AutoSize = true; lblLoaiDv.Location = new Point(24, 86); lblLoaiDv.Text = "Loại DV:";
            lblNgayDv.AutoSize = true; lblNgayDv.Location = new Point(24, 116); lblNgayDv.Text = "Ngày:";
            lblMaKtv.AutoSize = true; lblMaKtv.Location = new Point(24, 146); lblMaKtv.Text = "Mã KTV:";
            lblKetQua.AutoSize = true; lblKetQua.Location = new Point(24, 180); lblKetQua.Text = "Kết quả:";

            lblMaHsbaValue.AutoSize = true; lblMaHsbaValue.Location = new Point(130, 56);
            lblLoaiDvValue.AutoSize = true; lblLoaiDvValue.Location = new Point(130, 86);
            lblNgayDvValue.AutoSize = true; lblNgayDvValue.Location = new Point(130, 116);
            lblMaKtvValue.AutoSize = true; lblMaKtvValue.Location = new Point(130, 146);

            txtKetQua.Location = new Point(130, 176);
            txtKetQua.Multiline = true;
            txtKetQua.ReadOnly = true;
            txtKetQua.ScrollBars = ScrollBars.Vertical;
            txtKetQua.Size = new Size(360, 100);

            btnClose.Location = new Point(410, 292);
            btnClose.Size = new Size(80, 30);
            btnClose.Text = "Đóng";
            btnClose.Click += BtnClose_Click;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(520, 340);
            Controls.Add(lblHeader);
            Controls.Add(lblMaHsba); Controls.Add(lblMaHsbaValue);
            Controls.Add(lblLoaiDv); Controls.Add(lblLoaiDvValue);
            Controls.Add(lblNgayDv); Controls.Add(lblNgayDvValue);
            Controls.Add(lblMaKtv); Controls.Add(lblMaKtvValue);
            Controls.Add(lblKetQua); Controls.Add(txtKetQua);
            Controls.Add(btnClose);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "DichVuDetailView";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Chi tiết dịch vụ";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
