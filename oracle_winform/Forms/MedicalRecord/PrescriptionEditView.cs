using System;
using System.Drawing;
using System.Windows.Forms;

namespace oracle_winform.Forms.MedicalRecord
{
    public partial class PrescriptionEditView : Form
    {
        public DateTime NgayDt => dtpNgayDt.Value;
        public string TenThuoc => txtTenThuoc.Text.Trim();
        public string LieuDung => txtLieuDung.Text.Trim();

        public PrescriptionEditView(DateTime? ngayDt = null, string tenThuoc = "", string lieuDung = "")
        {
            InitializeComponent();
            dtpNgayDt.Value = ngayDt ?? DateTime.Today;
            txtTenThuoc.Text = tenThuoc;
            txtLieuDung.Text = lieuDung;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenThuoc.Text))
            {
                MessageBox.Show("Vui lòng nhập tên thuốc.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
