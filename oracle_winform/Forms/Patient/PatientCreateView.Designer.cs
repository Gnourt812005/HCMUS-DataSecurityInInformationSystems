namespace oracle_winform.Forms.Patient
{
    partial class PatientCreateView
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTen;
        private Label lblPhai;
        private Label lblNgaySinh;
        private Label lblCccd;
        private TextBox txtTenBn;
        private ComboBox cboPhai;
        private DateTimePicker dtpNgaySinh;
        private TextBox txtCccd;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblSoNha;
        private TextBox txtSoNha;
        private Label lblTenDuong;
        private TextBox txtTenDuong;
        private Label lblQuanHuyen;
        private TextBox txtQuanHuyen;
        private Label lblTinhTp;
        private TextBox txtTinhTp;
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
            lblTen = new Label();
            lblPhai = new Label();
            lblNgaySinh = new Label();
            lblCccd = new Label();
            txtTenBn = new TextBox();
            cboPhai = new ComboBox();
            dtpNgaySinh = new DateTimePicker();
            txtCccd = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblSoNha = new Label();
            txtSoNha = new TextBox();
            lblTenDuong = new Label();
            txtTenDuong = new TextBox();
            lblQuanHuyen = new Label();
            txtQuanHuyen = new TextBox();
            lblTinhTp = new Label();
            txtTinhTp = new TextBox();
            SuspendLayout();
            // 
            // lblTen
            // 
            lblTen.AutoSize = true;
            lblTen.Location = new Point(24, 30);
            lblTen.Name = "lblTen";
            lblTen.Size = new Size(45, 15);
            lblTen.TabIndex = 0;
            lblTen.Text = "Tên:";
            // 
            // lblPhai
            // 
            lblPhai.AutoSize = true;
            lblPhai.Location = new Point(24, 70);
            lblPhai.Name = "lblPhai";
            lblPhai.Size = new Size(36, 15);
            lblPhai.TabIndex = 1;
            lblPhai.Text = "Phái:";
            // 
            // lblNgaySinh
            // 
            lblNgaySinh.AutoSize = true;
            lblNgaySinh.Location = new Point(24, 110);
            lblNgaySinh.Name = "lblNgaySinh";
            lblNgaySinh.Size = new Size(66, 15);
            lblNgaySinh.TabIndex = 2;
            lblNgaySinh.Text = "Ngày sinh:";
            //  Af
            // lblCccd
            // 
            lblCccd.AutoSize = true;
            lblCccd.Location = new Point(24, 150);
            lblCccd.Name = "lblCccd";
            lblCccd.Size = new Size(38, 15);
            lblCccd.TabIndex = 3;
            lblCccd.Text = "CCCD:";
            // 
            // txtTenBn
            // 
            txtTenBn.Location = new Point(120, 26);
            txtTenBn.Name = "txtTenBn";
            txtTenBn.Size = new Size(280, 23);
            txtTenBn.TabIndex = 4;
            // 
            // cboPhai
            // 
            cboPhai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPhai.FormattingEnabled = true;
            cboPhai.Items.AddRange(new object[] { "Nam", "Nữ" });
            cboPhai.Location = new Point(120, 66);
            cboPhai.Name = "cboPhai";
            cboPhai.Size = new Size(120, 23);
            cboPhai.TabIndex = 5;
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Format = DateTimePickerFormat.Short;
            dtpNgaySinh.Location = new Point(120, 106);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(180, 23);
            dtpNgaySinh.TabIndex = 6;
            // 
            // txtCccd
            // 
            txtCccd.Location = new Point(120, 146);
            txtCccd.MaxLength = 12;
            txtCccd.Name = "txtCccd";
            txtCccd.Size = new Size(200, 23);
            txtCccd.TabIndex = 7;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(24, 190);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(60, 15);
            lblPassword.Text = "Mật khẩu:";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(120, 186);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(200, 23);
            txtPassword.TabIndex = 8;
            // 
            // lblSoNha
            // 
            lblSoNha.AutoSize = true;
            lblSoNha.Location = new Point(24, 230);
            lblSoNha.Name = "lblSoNha";
            lblSoNha.Size = new Size(47, 15);
            lblSoNha.Text = "Số nhà:";
            // 
            // txtSoNha
            // 
            txtSoNha.Location = new Point(120, 226);
            txtSoNha.Name = "txtSoNha";
            txtSoNha.Size = new Size(280, 23);
            txtSoNha.TabIndex = 9;
            // 
            // lblTenDuong
            // 
            lblTenDuong.AutoSize = true;
            lblTenDuong.Location = new Point(24, 270);
            lblTenDuong.Name = "lblTenDuong";
            lblTenDuong.Size = new Size(65, 15);
            lblTenDuong.Text = "Tên đường:";
            // 
            // txtTenDuong
            // 
            txtTenDuong.Location = new Point(120, 266);
            txtTenDuong.Name = "txtTenDuong";
            txtTenDuong.Size = new Size(280, 23);
            txtTenDuong.TabIndex = 10;
            // 
            // lblQuanHuyen
            // 
            lblQuanHuyen.AutoSize = true;
            lblQuanHuyen.Location = new Point(24, 310);
            lblQuanHuyen.Name = "lblQuanHuyen";
            lblQuanHuyen.Size = new Size(78, 15);
            lblQuanHuyen.Text = "Quận/Huyện:";
            // 
            // txtQuanHuyen
            // 
            txtQuanHuyen.Location = new Point(120, 306);
            txtQuanHuyen.Name = "txtQuanHuyen";
            txtQuanHuyen.Size = new Size(280, 23);
            txtQuanHuyen.TabIndex = 11;
            // 
            // lblTinhTp
            // 
            lblTinhTp.AutoSize = true;
            lblTinhTp.Location = new Point(24, 350);
            lblTinhTp.Name = "lblTinhTp";
            lblTinhTp.Size = new Size(51, 15);
            lblTinhTp.Text = "Tỉnh/TP:";
            // 
            // txtTinhTp
            // 
            txtTinhTp.Location = new Point(120, 346);
            txtTinhTp.Name = "txtTinhTp";
            txtTinhTp.Size = new Size(280, 23);
            txtTinhTp.TabIndex = 12;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(240, 400);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(80, 28);
            btnSave.TabIndex = 13;
            btnSave.Text = "Lưu";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += BtnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(330, 400);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(80, 28);
            btnCancel.TabIndex = 14;
            btnCancel.Text = "Hủy";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += BtnCancel_Click;
            // 
            // PatientCreateView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(430, 450);
            Controls.Add(lblTinhTp);
            Controls.Add(txtTinhTp);
            Controls.Add(lblQuanHuyen);
            Controls.Add(txtQuanHuyen);
            Controls.Add(lblTenDuong);
            Controls.Add(txtTenDuong);
            Controls.Add(lblSoNha);
            Controls.Add(txtSoNha);
            Controls.Add(lblPassword);
            Controls.Add(txtPassword);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(txtCccd);
            Controls.Add(dtpNgaySinh);
            Controls.Add(cboPhai);
            Controls.Add(txtTenBn);
            Controls.Add(lblCccd);
            Controls.Add(lblNgaySinh);
            Controls.Add(lblPhai);
            Controls.Add(lblTen);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "PatientCreateView";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Tạo bệnh nhân";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
