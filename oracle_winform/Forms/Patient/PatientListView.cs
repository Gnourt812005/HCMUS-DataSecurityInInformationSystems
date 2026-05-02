using Microsoft.Extensions.DependencyInjection;
using oracle_winform.Services.Patient;
using oracle_winform.ViewModels.Patient;

namespace oracle_winform.Forms.Patient
{
    public partial class PatientListView : Form
    {
        private readonly BindingSource _bindingSource = new();
        private readonly PatientListViewModel _viewModel;
        private readonly IPatientService _patientService;

        public PatientListView()
        {
            InitializeComponent();

            _patientService = Program.ServiceProvider?.GetRequiredService<IPatientService>()
                ?? throw new InvalidOperationException("Service provider is not initialized.");

            _viewModel = new PatientListViewModel(_patientService);
            _viewModel.ErrorOccurred += OnErrorOccurred;

            _bindingSource.DataSource = _viewModel.Patients;
            dgvPatients.DataSource = _bindingSource;

            Shown += PatientListView_Shown;
        }

        private async void PatientListView_Shown(object? sender, EventArgs e)
        {
            await _viewModel.LoadPatientsAsync();
            _bindingSource.ResetBindings(false);
            UpdatePageInfo(_viewModel.CurrentPage, _viewModel.TotalPages);
        }

        private async void BtnCreate_Click(object? sender, EventArgs e)
        {
            using var createForm = new PatientCreateView();
            if (createForm.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            await _viewModel.CreatePatientAsync(
                identifier: createForm.Cccd,
                password: createForm.Password,
                tenBn: createForm.TenBn,
                phai: createForm.Phai,
                ngaySinh: createForm.NgaySinh,
                soNha: createForm.SoNha,
                tenDuong: createForm.TenDuong,
                quanHuyen: createForm.QuanHuyen,
                tinhTp: createForm.TinhTp);

            UpdatePageInfo(_viewModel.CurrentPage, _viewModel.TotalPages);
            _bindingSource.ResetBindings(false);
        }

        private void BtnViewDetail_Click(object? sender, EventArgs e)
        {
            OpenSelectedDetail();
        }

        private void DgvPatients_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                OpenSelectedDetail();
            }
        }

        private async void BtnPreviousPage_Click(object? sender, EventArgs e)
        {
            await _viewModel.PreviousPageAsync();
            UpdatePageInfo(_viewModel.CurrentPage, _viewModel.TotalPages);
            _bindingSource.ResetBindings(false);
        }

        private async void BtnNextPage_Click(object? sender, EventArgs e)
        {
            await _viewModel.NextPageAsync();
            UpdatePageInfo(_viewModel.CurrentPage, _viewModel.TotalPages);
            _bindingSource.ResetBindings(false);
        }

        private void UpdatePageInfo(int currentPage, int totalPages)
        {
            lblPageInfo.Text = $"Page {currentPage} / {totalPages}";
            btnPreviousPage.Enabled = currentPage > 1;
            btnNextPage.Enabled = currentPage < totalPages;
        }

        private void OpenSelectedDetail()
        {
            if (dgvPatients.CurrentRow?.DataBoundItem is not PatientListItemViewModel patient)
            {
                MessageBox.Show("Vui lòng chọn một bệnh nhân.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var detail = new PatientDetailView(patient.MaBn, _patientService);
            detail.ShowDialog(this);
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
