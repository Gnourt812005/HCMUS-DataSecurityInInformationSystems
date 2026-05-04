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
        private NumericUpDown numMaKtv;
        private TextBox txtKetQua;
        private Button btnClose;
        private Button btnEdit;
        private Button btnSaveMaKtv;
        private Button btnSaveKetQua;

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
            numMaKtv = new NumericUpDown();
            txtKetQua = new TextBox();
            btnClose = new Button();
            btnEdit = new Button();
            btnSaveMaKtv = new Button();
            btnSaveKetQua = new Button();
            ((System.ComponentModel.ISupportInitialize)numMaKtv).BeginInit();
            SuspendLayout();

            // lblHeader
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblHeader.ForeColor = Color.FromArgb(45, 45, 45);
            lblHeader.Location = new Point(20, 15);
            lblHeader.Text = "Chi tiết dịch vụ";

            // btnEdit (Move to Upper Right)
            btnEdit.Location = new Point(410, 15);
            btnEdit.Size = new Size(80, 30);
            btnEdit.Text = "Edit";
            btnEdit.BackColor = Color.FromArgb(0, 120, 215);
            btnEdit.ForeColor = Color.White;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Click += BtnEdit_Click;

            // Labels
            lblMaHsba.AutoSize = true; lblMaHsba.Location = new Point(24, 60); lblMaHsba.Text = "Mã HSBA:";
            lblLoaiDv.AutoSize = true; lblLoaiDv.Location = new Point(24, 95); lblLoaiDv.Text = "Loại DV:";
            lblNgayDv.AutoSize = true; lblNgayDv.Location = new Point(24, 130); lblNgayDv.Text = "Ngày:";
            lblMaKtv.AutoSize = true; lblMaKtv.Location = new Point(24, 165); lblMaKtv.Text = "Mã KTV:";
            lblKetQua.AutoSize = true; lblKetQua.Location = new Point(24, 205); lblKetQua.Text = "Kết quả:";

            // Values (Read-only labels)
            lblMaHsbaValue.AutoSize = true; lblMaHsbaValue.Location = new Point(130, 60); lblMaHsbaValue.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblLoaiDvValue.AutoSize = true; lblLoaiDvValue.Location = new Point(130, 95); lblLoaiDvValue.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNgayDvValue.AutoSize = true; lblNgayDvValue.Location = new Point(130, 130); lblNgayDvValue.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            // numMaKtv
            numMaKtv.Location = new Point(130, 163);
            numMaKtv.Size = new Size(120, 23);
            numMaKtv.Maximum = 999999;
            numMaKtv.Enabled = false;

            // btnSaveMaKtv
            btnSaveMaKtv.Location = new Point(260, 162);
            btnSaveMaKtv.Size = new Size(60, 25);
            btnSaveMaKtv.Text = "Lưu";
            btnSaveMaKtv.Visible = false;
            btnSaveMaKtv.Click += BtnSaveMaKtv_Click;

            // txtKetQua
            txtKetQua.Location = new Point(130, 202);
            txtKetQua.Multiline = true;
            txtKetQua.ReadOnly = true;
            txtKetQua.ScrollBars = ScrollBars.Vertical;
            txtKetQua.Size = new Size(360, 80);

            // btnSaveKetQua
            btnSaveKetQua.Location = new Point(130, 288);
            btnSaveKetQua.Size = new Size(100, 25);
            btnSaveKetQua.Text = "Lưu kết quả";
            btnSaveKetQua.Visible = false;
            btnSaveKetQua.Click += BtnSaveKetQua_Click;

            // btnClose
            btnClose.Location = new Point(410, 330);
            btnClose.Size = new Size(80, 30);
            btnClose.Text = "Đóng";
            btnClose.Click += BtnClose_Click;

            // Form
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(520, 380);
            Controls.Add(lblHeader);
            Controls.Add(btnEdit);
            Controls.Add(lblMaHsba); Controls.Add(lblMaHsbaValue);
            Controls.Add(lblLoaiDv); Controls.Add(lblLoaiDvValue);
            Controls.Add(lblNgayDv); Controls.Add(lblNgayDvValue);
            Controls.Add(lblMaKtv); Controls.Add(numMaKtv); Controls.Add(btnSaveMaKtv);
            Controls.Add(lblKetQua); Controls.Add(txtKetQua); Controls.Add(btnSaveKetQua);
            Controls.Add(btnClose);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "DichVuDetailView";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Chi tiết dịch vụ";
            ((System.ComponentModel.ISupportInitialize)numMaKtv).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
