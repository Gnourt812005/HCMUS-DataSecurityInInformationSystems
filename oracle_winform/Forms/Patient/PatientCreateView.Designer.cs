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
            // btnSave
            // 
            btnSave.Location = new Point(240, 200);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(80, 28);
            btnSave.TabIndex = 8;
            btnSave.Text = "Lưu";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += BtnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(330, 200);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(80, 28);
            btnCancel.TabIndex = 9;
            btnCancel.Text = "Hủy";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += BtnCancel_Click;
            // 
            // PatientCreateView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(430, 260);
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
