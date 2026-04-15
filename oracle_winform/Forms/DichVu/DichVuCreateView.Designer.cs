namespace oracle_winform.Forms.DichVu
{
    partial class DichVuCreateView
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblMaHsba;
        private Label lblLoaiDv;
        private Label lblNgayDv;
        private TextBox txtMaHsba;
        private TextBox txtLoaiDv;
        private DateTimePicker dtpNgayDv;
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
            txtMaHsba = new TextBox();
            txtLoaiDv = new TextBox();
            dtpNgayDv = new DateTimePicker();
            btnSave = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblMaHsba
            // 
            lblMaHsba.AutoSize = true;
            lblMaHsba.Location = new Point(24, 28);
            lblMaHsba.Name = "lblMaHsba";
            lblMaHsba.Size = new Size(60, 15);
            lblMaHsba.TabIndex = 0;
            lblMaHsba.Text = "Mã HSBA:";
            // 
            // lblLoaiDv
            // 
            lblLoaiDv.AutoSize = true;
            lblLoaiDv.Location = new Point(24, 63);
            lblLoaiDv.Name = "lblLoaiDv";
            lblLoaiDv.Size = new Size(32, 15);
            lblLoaiDv.TabIndex = 1;
            lblLoaiDv.Text = "Loại:";
            // 
            // lblNgayDv
            // 
            lblNgayDv.AutoSize = true;
            lblNgayDv.Location = new Point(24, 98);
            lblNgayDv.Name = "lblNgayDv";
            lblNgayDv.Size = new Size(38, 15);
            lblNgayDv.TabIndex = 2;
            lblNgayDv.Text = "Ngày:";
            // 
            // txtMaHsba
            // 
            txtMaHsba.Location = new Point(120, 25);
            txtMaHsba.Name = "txtMaHsba";
            txtMaHsba.Size = new Size(180, 23);
            txtMaHsba.TabIndex = 5;
            // 
            // txtLoaiDv
            // 
            txtLoaiDv.Location = new Point(120, 60);
            txtLoaiDv.Name = "txtLoaiDv";
            txtLoaiDv.Size = new Size(280, 23);
            txtLoaiDv.TabIndex = 6;
            // 
            // dtpNgayDv
            // 
            dtpNgayDv.Format = DateTimePickerFormat.Short;
            dtpNgayDv.Location = new Point(120, 95);
            dtpNgayDv.Name = "dtpNgayDv";
            dtpNgayDv.Size = new Size(180, 23);
            dtpNgayDv.TabIndex = 7;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(239, 145);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(80, 28);
            btnSave.TabIndex = 10;
            btnSave.Text = "Lưu";
            btnSave.Click += BtnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(325, 145);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(80, 28);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "Hủy";
            btnCancel.Click += BtnCancel_Click;
            // 
            // DichVuCreateView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(430, 186);
            Controls.Add(lblMaHsba);
            Controls.Add(lblLoaiDv);
            Controls.Add(lblNgayDv);
            Controls.Add(txtMaHsba);
            Controls.Add(txtLoaiDv);
            Controls.Add(dtpNgayDv);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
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
