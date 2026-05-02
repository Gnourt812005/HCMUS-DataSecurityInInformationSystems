using System;
using System.Windows.Forms;

namespace oracle_winform.Forms.Patient
{
    public partial class PatientCreateView : Form
    {
        public string TenBn => txtTenBn.Text.Trim();
        public int Phai => cboPhai.SelectedIndex == 0 ? 1 : 0; // 1 for Nam (Male), 0 for Nữ (Female)
        public DateTime NgaySinh => dtpNgaySinh.Value.Date;
        public string Cccd => txtCccd.Text.Trim();
        public string Password => txtPassword.Text.Trim();
        public string SoNha => txtSoNha.Text.Trim();
        public string TenDuong => txtTenDuong.Text.Trim();
        public string QuanHuyen => txtQuanHuyen.Text.Trim();
        public string TinhTp => txtTinhTp.Text.Trim();

        public PatientCreateView()
        {
            InitializeComponent();
            cboPhai.SelectedIndex = 0;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TenBn) || string.IsNullOrWhiteSpace(Cccd) || string.IsNullOrWhiteSpace(Password))
            {
                MessageBox.Show("Vui lòng nhập Tên BN, CCCD và Mật khẩu.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
