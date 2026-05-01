namespace oracle_winform.Forms.MedicalRecord
{
    partial class AllocateDoctorView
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblMaHsba = new System.Windows.Forms.Label();
            txtMaHsba = new System.Windows.Forms.TextBox();
            lblMaBs = new System.Windows.Forms.Label();
            txtMaBs = new System.Windows.Forms.TextBox();
            lblMaKhoa = new System.Windows.Forms.Label();
            txtMaKhoa = new System.Windows.Forms.TextBox();
            btnUpdate = new System.Windows.Forms.Button();
            btnCancel = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // lblMaHsba
            // 
            lblMaHsba.AutoSize = true;
            lblMaHsba.Location = new System.Drawing.Point(30, 30);
            lblMaHsba.Name = "lblMaHsba";
            lblMaHsba.Size = new System.Drawing.Size(59, 15);
            lblMaHsba.TabIndex = 0;
            lblMaHsba.Text = "Mã HSBA:";
            // 
            // txtMaHsba
            // 
            txtMaHsba.Location = new System.Drawing.Point(120, 27);
            txtMaHsba.Name = "txtMaHsba";
            txtMaHsba.Size = new System.Drawing.Size(200, 23);
            txtMaHsba.TabIndex = 1;
            // 
            // lblMaBs
            // 
            lblMaBs.AutoSize = true;
            lblMaBs.Location = new System.Drawing.Point(30, 70);
            lblMaBs.Name = "lblMaBs";
            lblMaBs.Size = new System.Drawing.Size(43, 15);
            lblMaBs.TabIndex = 2;
            lblMaBs.Text = "Mã BS:";
            // 
            // txtMaBs
            // 
            txtMaBs.Location = new System.Drawing.Point(120, 67);
            txtMaBs.Name = "txtMaBs";
            txtMaBs.Size = new System.Drawing.Size(200, 23);
            txtMaBs.TabIndex = 3;
            // 
            // lblMaKhoa
            // 
            lblMaKhoa.AutoSize = true;
            lblMaKhoa.Location = new System.Drawing.Point(30, 110);
            lblMaKhoa.Name = "lblMaKhoa";
            lblMaKhoa.Size = new System.Drawing.Size(57, 15);
            lblMaKhoa.TabIndex = 4;
            lblMaKhoa.Text = "Mã Khoa:";
            // 
            // txtMaKhoa
            // 
            txtMaKhoa.Location = new System.Drawing.Point(120, 107);
            txtMaKhoa.Name = "txtMaKhoa";
            txtMaKhoa.Size = new System.Drawing.Size(200, 23);
            txtMaKhoa.TabIndex = 5;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new System.Drawing.Point(90, 160);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new System.Drawing.Size(100, 30);
            btnUpdate.TabIndex = 6;
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.Location = new System.Drawing.Point(220, 160);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new System.Drawing.Size(100, 30);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "Hủy";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // AllocateDoctorView
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(359, 216);
            Controls.Add(btnCancel);
            Controls.Add(btnUpdate);
            Controls.Add(txtMaKhoa);
            Controls.Add(lblMaKhoa);
            Controls.Add(txtMaBs);
            Controls.Add(lblMaBs);
            Controls.Add(txtMaHsba);
            Controls.Add(lblMaHsba);
            Name = "AllocateDoctorView";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Điều phối bác sĩ";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblMaHsba;
        private System.Windows.Forms.TextBox txtMaHsba;
        private System.Windows.Forms.Label lblMaBs;
        private System.Windows.Forms.TextBox txtMaBs;
        private System.Windows.Forms.Label lblMaKhoa;
        private System.Windows.Forms.TextBox txtMaKhoa;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnCancel;
    }
}