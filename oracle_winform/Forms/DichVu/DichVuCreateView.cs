namespace oracle_winform.Forms.DichVu
{
    public partial class DichVuCreateView : Form
    {
        public int MaHsba => int.TryParse(txtMaHsba.Text.Trim(), out var v) ? v : 0;
        public string LoaiDv => txtLoaiDv.Text.Trim();
        public DateTime NgayDv => dtpNgayDv.Value.Date;
        public int MaKtv => int.TryParse(txtMaKtv.Text.Trim(), out var v) ? v : 0;
        public string KetQua => txtKetQua.Text.Trim();

        public DichVuCreateView(int? maHsba = null)
        {
            InitializeComponent();
            if (maHsba.HasValue)
            {
                txtMaHsba.Text = maHsba.Value.ToString();
                txtMaHsba.ReadOnly = true;
            }
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (MaHsba <= 0 || MaKtv <= 0 || string.IsNullOrWhiteSpace(LoaiDv))
            {
                MessageBox.Show("Vui lòng nh?p MÃ HSBA, LO?I DV và MÃ KTV h?p l?.", "Thi?u thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
