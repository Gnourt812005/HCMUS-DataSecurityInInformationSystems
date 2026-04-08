namespace oracle_winform.Forms.MedicalRecord
{
    public partial class MedicalRecordCreateView : Form
    {
        public int MaBn => int.TryParse(txtMaBn.Text.Trim(), out int maBn) ? maBn : 0;
        public DateTime Ngay => dtpNgay.Value.Date;
        public int MaBs => int.TryParse(txtMaBs.Text.Trim(), out int maBs) ? maBs : 0;
        public string MaKhoa => txtMaKhoa.Text.Trim();
        public string ChanDoan => txtChanDoan.Text.Trim();
        public string DieuTri => txtDieuTri.Text.Trim();
        public string KetLuan => txtKetLuan.Text.Trim();

        public MedicalRecordCreateView()
        {
            InitializeComponent();
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (MaBn == 0 || MaBs == 0 || string.IsNullOrWhiteSpace(MaKhoa))
            {
                MessageBox.Show("Vui lòng nhập Mã BN, Mã BS và Mã Khoa hợp lệ.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
