using oracle_winform.Services.Patient;
using oracle_winform.ViewModels.Patient;

namespace oracle_winform.Forms.Patient
{
    public partial class PatientDetailView : Form
    {
        private readonly PatientDetailViewModel _viewModel;
        private readonly int _patientId;

        public PatientDetailView(int patientId, MockPatientService mockPatientService)
        {
            InitializeComponent();

            _patientId = patientId;
            _viewModel = new PatientDetailViewModel(mockPatientService);
            _viewModel.ErrorOccurred += OnErrorOccurred;

            Shown += PatientDetailView_Shown;
        }

        private async void PatientDetailView_Shown(object? sender, EventArgs e)
        {
            await _viewModel.LoadByIdAsync(_patientId);
            BindData();
        }

        private void BindData()
        {
            lblMaBnValue.Text = _viewModel.MaBn.ToString();
            lblTenBnValue.Text = _viewModel.TenBn;
            lblPhaiValue.Text = _viewModel.Phai;
            lblNgaySinhValue.Text = _viewModel.NgaySinh.ToString("dd/MM/yyyy");
            lblCccdValue.Text = _viewModel.Cccd;
            lblSoNhaValue.Text = _viewModel.SoNha ?? string.Empty;
            lblTenDuongValue.Text = _viewModel.TenDuong ?? string.Empty;
            lblQuanHuyenValue.Text = _viewModel.QuanHuyen ?? string.Empty;
            lblTinhTpValue.Text = _viewModel.TinhTp ?? string.Empty;
            txtTienSuBenh.Text = _viewModel.TienSuBenh ?? string.Empty;
            txtTienSuBenhGd.Text = _viewModel.TienSuBenhGd ?? string.Empty;
            txtDiUngThuoc.Text = _viewModel.DiUngThuoc ?? string.Empty;
        }

        private void BtnClose_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void OnErrorOccurred(object? sender, string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _viewModel.ErrorOccurred -= OnErrorOccurred;
            base.OnFormClosing(e);
        }
    }
}
