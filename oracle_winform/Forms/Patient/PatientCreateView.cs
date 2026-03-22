namespace oracle_winform.Forms.Patient
{
    public partial class PatientCreateView : Form
    {
        public string TenBn => txtTenBn.Text.Trim();
        public string Phai => cboPhai.SelectedItem?.ToString() ?? "";
        public DateTime NgaySinh => dtpNgaySinh.Value.Date;
        public string Cccd => txtCccd.Text.Trim();

        public PatientCreateView()
        {
            InitializeComponent();
            cboPhai.SelectedIndex = 0;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TenBn) || string.IsNullOrWhiteSpace(Cccd))
            {
                MessageBox.Show("Vui lòng nh?p TÊNBN và CCCD.", "Thi?u thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
