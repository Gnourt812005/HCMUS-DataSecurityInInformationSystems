using Microsoft.Extensions.DependencyInjection;
using oracle_winform.Models.Medical_history;
using oracle_winform.Services.Medical_history;
using oracle_winform.Services.Prescription;
using oracle_winform.ViewModels.MedicalRecord;

namespace oracle_winform.Forms.MedicalRecord
{
    public partial class MedicalRecordListView : Form
    {
        private readonly BindingSource _bindingSource = new();
        private readonly IMedicalHistoryService _medicalHistoryService;
        private readonly IHsbaDvService? _hsbaDvService;
        private readonly IPrescriptionService? _prescriptionService;
        private readonly MedicalRecordListViewModel _viewModel;

        public MedicalRecordListView(
            IMedicalHistoryService medicalHistoryService,
            IHsbaDvService? hsbaDvService,
            IPrescriptionService? prescriptionService)
        {
            InitializeComponent();

            _medicalHistoryService = medicalHistoryService;
            _hsbaDvService = hsbaDvService;
            _prescriptionService = prescriptionService;
            _viewModel = new MedicalRecordListViewModel(_medicalHistoryService);
            _viewModel.ErrorOccurred += OnErrorOccurred;

            _bindingSource.DataSource = _viewModel.MedicalRecords;
            dgvMedicalRecords.DataSource = _bindingSource;

            Shown += MedicalRecordListView_Shown;

            btnNextPage.Click += BtnNextPage_Click;
            btnPreviousPage.Click += BtnPreviousPage_Click;
            btnViewDetail.Click += BtnViewDetail_Click;
            btnCreate.Click += BtnCreate_Click;
            btnAllocate.Click += BtnAllocate_Click;
            dgvMedicalRecords.CellDoubleClick += DgvMedicalRecords_CellDoubleClick;
        }

        private async void MedicalRecordListView_Shown(object? sender, EventArgs e)
        {
            await _viewModel.LoadMedicalRecordsAsync();
            _bindingSource.ResetBindings(false);
            UpdatePaginationLabel();
        }

        private void UpdatePaginationLabel()
        {
            lblPageInfo.Text = $"Page {_viewModel.CurrentPage} / {_viewModel.TotalPages}";
            btnPreviousPage.Enabled = _viewModel.CurrentPage > 1;
            btnNextPage.Enabled = _viewModel.CurrentPage < _viewModel.TotalPages;
        }

        private async void BtnNextPage_Click(object? sender, EventArgs e)
        {
            await _viewModel.NextPageAsync();
            _bindingSource.ResetBindings(false);
            UpdatePaginationLabel();
        }

        private async void BtnPreviousPage_Click(object? sender, EventArgs e)
        {
            await _viewModel.PreviousPageAsync();
            _bindingSource.ResetBindings(false);
            UpdatePaginationLabel();
        }

        private async void BtnCreate_Click(object? sender, EventArgs e)
        {
            using var createForm = new MedicalRecordCreateView();
            if (createForm.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            await _viewModel.CreateMedicalRecordAsync(
                createForm.MaBn,
                createForm.Ngay,
                createForm.ChanDoan,
                createForm.DieuTri,
                createForm.MaBs,
                createForm.MaKhoa,
                createForm.KetLuan);

            UpdatePaginationLabel();
            _bindingSource.ResetBindings(false);
        }

        private void BtnViewDetail_Click(object? sender, EventArgs e)
        {
            OpenSelectedDetail();
        }

        private void DgvMedicalRecords_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                OpenSelectedDetail();
            }
        }

        private void OpenSelectedDetail()
        {
            if (dgvMedicalRecords.CurrentRow?.DataBoundItem is not MedicalHistory record)
            {
                MessageBox.Show("Vui lòng chọn một hồ sơ bệnh án.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var detail = new MedicalRecordDetailView(record.MaHsba, _medicalHistoryService, _hsbaDvService, _prescriptionService);
            detail.ShowDialog(this);
        }

        private void BtnAllocate_Click(object? sender, EventArgs e)
        {
            int? maHsba = null;
            if (dgvMedicalRecords.CurrentRow?.DataBoundItem is MedicalHistory record)
            {
                maHsba = record.MaHsba;
            }

            using var allocateForm = new AllocateDoctorView(maHsba, _viewModel);
            if (allocateForm.ShowDialog(this) == DialogResult.OK)
            {
                // Refresh list if needed after update
                _bindingSource.ResetBindings(false);
            }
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
