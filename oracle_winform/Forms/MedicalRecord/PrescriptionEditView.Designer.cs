using System;
using System.Drawing;
using System.Windows.Forms;

namespace oracle_winform.Forms.MedicalRecord
{
    partial class PrescriptionEditView
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
            this.lblNgayDt = new Label();
            this.dtpNgayDt = new DateTimePicker();
            this.lblTenThuoc = new Label();
            this.txtTenThuoc = new TextBox();
            this.lblLieuDung = new Label();
            this.txtLieuDung = new TextBox();
            this.btnSave = new Button();
            this.btnCancel = new Button();
            this.SuspendLayout();

            this.lblNgayDt.AutoSize = true;
            this.lblNgayDt.Location = new Point(20, 20);
            this.lblNgayDt.Text = "Ngày kê đơn:";

            this.dtpNgayDt.Location = new Point(120, 16);
            this.dtpNgayDt.Format = DateTimePickerFormat.Short;

            this.lblTenThuoc.AutoSize = true;
            this.lblTenThuoc.Location = new Point(20, 60);
            this.lblTenThuoc.Text = "Tên thuốc:";

            this.txtTenThuoc.Location = new Point(120, 56);
            this.txtTenThuoc.Size = new Size(200, 23);

            this.lblLieuDung.AutoSize = true;
            this.lblLieuDung.Location = new Point(20, 100);
            this.lblLieuDung.Text = "Liều dùng:";

            this.txtLieuDung.Location = new Point(120, 96);
            this.txtLieuDung.Size = new Size(200, 23);

            this.btnSave.Location = new Point(160, 140);
            this.btnSave.Text = "Lưu";
            this.btnSave.Click += new EventHandler(this.BtnSave_Click);

            this.btnCancel.Location = new Point(245, 140);
            this.btnCancel.Text = "Hủy";
            this.btnCancel.Click += new EventHandler(this.BtnCancel_Click);

            this.ClientSize = new Size(350, 190);
            this.Controls.Add(lblNgayDt);
            this.Controls.Add(dtpNgayDt);
            this.Controls.Add(lblTenThuoc);
            this.Controls.Add(txtTenThuoc);
            this.Controls.Add(lblLieuDung);
            this.Controls.Add(txtLieuDung);
            this.Controls.Add(btnSave);
            this.Controls.Add(btnCancel);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Chi tiết đơn thuốc";
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Label lblNgayDt;
        private DateTimePicker dtpNgayDt;
        private Label lblTenThuoc;
        private TextBox txtTenThuoc;
        private Label lblLieuDung;
        private TextBox txtLieuDung;
        private Button btnSave;
        private Button btnCancel;
    }
}
