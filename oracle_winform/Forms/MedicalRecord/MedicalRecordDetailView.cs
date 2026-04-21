using oracle_winform.ViewModels.MedicalRecord;
using oracle_winform.Forms.DichVu;
using oracle_winform.Models.Medical_history;
using oracle_winform.Models.Prescription;
using oracle_winform.Services.Medical_history;
using oracle_winform.Services.Prescription;

namespace oracle_winform.Forms.MedicalRecord
{
    public partial class MedicalRecordDetailView : Form
    {
        private readonly MedicalRecordDetailViewModel _viewModel;
        private readonly int _hsbaId;
        private readonly BindingSource _servicesBindingSource = new();
        private readonly BindingSource _prescriptionsBindingSource = new();

        public MedicalRecordDetailView(
            int hsbaId,
            IMedicalHistoryService medicalHistoryService,
            IHsbaDvService hsbaDvService,
            IPrescriptionService prescriptionService)
        {
            InitializeComponent();

            _hsbaId = hsbaId;
            _viewModel = new MedicalRecordDetailViewModel(medicalHistoryService, hsbaDvService, prescriptionService);
            _viewModel.ErrorOccurred += OnErrorOccurred;

            _servicesBindingSource.DataSource = _viewModel.Services;
            dgvServices.DataSource = _servicesBindingSource;

            _prescriptionsBindingSource.DataSource = _viewModel.Prescriptions;
            dgvPrescriptions.DataSource = _prescriptionsBindingSource;

            Shown += MedicalRecordDetailView_Shown;
        }

        private async void MedicalRecordDetailView_Shown(object? sender, EventArgs e)
        {
            await _viewModel.LoadByIdAsync(_hsbaId);
            BindData();
            _servicesBindingSource.ResetBindings(false);
            _prescriptionsBindingSource.ResetBindings(false);
        }

        private void BindData()
        {
            lblMaHsbaValue.Text = _viewModel.MaHsba.ToString();
            lblMaBnValue.Text = _viewModel.MaBn.ToString();
            lblNgayValue.Text = _viewModel.Ngay.ToString("dd/MM/yyyy");
            lblMaBsValue.Text = _viewModel.MaBs.ToString();
            lblMaKhoaValue.Text = _viewModel.MaKhoa ?? string.Empty;

            txtChanDoan.Text = _viewModel.ChanDoan ?? string.Empty;
            txtDieuTri.Text = _viewModel.DieuTri ?? string.Empty;
            txtKetLuan.Text = _viewModel.KetLuan ?? string.Empty;
        }

        private void BtnClose_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private async void BtnUpdateGeneral_Click(object? sender, EventArgs e)
        {
            try
            {
                // Update properties in ViewModel
                _viewModel.ChanDoan = txtChanDoan.Text.Trim();
                _viewModel.DieuTri = txtDieuTri.Text.Trim();
                _viewModel.KetLuan = txtKetLuan.Text.Trim();

                // Call save method on ViewModel
                await _viewModel.UpdateMedicalRecordAsync();

                MessageBox.Show("Cập nhật thông tin chung thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Cập nhật thất bại: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnAddService_Click(object? sender, EventArgs e)
        {
            using var createForm = new DichVuCreateView(_hsbaId);
            if (createForm.ShowDialog(this) == DialogResult.OK)
            {
                var newService = new Models.Medical_history.MedicalHistoryService
                {
                    MaHsba = _hsbaId,
                    LoaiDv = createForm.LoaiDv,
                    NgayDv = createForm.NgayDv
                };
                await _viewModel.AddServiceAsync(newService);
                _servicesBindingSource.ResetBindings(false);
            }
        }

        private async void btnDeleteService_Click(object? sender, EventArgs e)
        {
            if (dgvServices.CurrentRow?.DataBoundItem is Models.Medical_history.MedicalHistoryService service)
            {
                var result = MessageBox.Show($"Bạn có chắc chắn muốn xóa dịch vụ {service.LoaiDv}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    await _viewModel.RemoveServiceAsync(service);
                    _servicesBindingSource.ResetBindings(false);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một dịch vụ để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void btnAddPrescription_Click(object? sender, EventArgs e)
        {
            using var editForm = new PrescriptionEditView();
            if (editForm.ShowDialog(this) == DialogResult.OK)
            {
                var newPrescription = new Prescription
                {
                    MaHsba = _hsbaId,
                    NgayDt = editForm.NgayDt,
                    TenThuoc = editForm.TenThuoc,
                    LieuDung = editForm.LieuDung
                };
                await _viewModel.AddPrescriptionAsync(newPrescription);
                _prescriptionsBindingSource.ResetBindings(false);
            }
        }

        private async void btnEditPrescription_Click(object? sender, EventArgs e)
        {
            if (dgvPrescriptions.CurrentRow?.DataBoundItem is Prescription prescription)
            {
                var ngayDtOld = prescription.NgayDt;
                var tenThuocOld = prescription.TenThuoc;
                using var editForm = new PrescriptionEditView(prescription.NgayDt, prescription.TenThuoc, prescription.LieuDung ?? string.Empty);
                if (editForm.ShowDialog(this) == DialogResult.OK)
                {
                    prescription.NgayDt = editForm.NgayDt;
                    prescription.TenThuoc = editForm.TenThuoc;
                    prescription.LieuDung = editForm.LieuDung;
                    await _viewModel.UpdatePrescriptionAsync(prescription, ngayDtOld, tenThuocOld);
                    _prescriptionsBindingSource.ResetBindings(false);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một đơn thuốc để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void btnDeletePrescription_Click(object? sender, EventArgs e)
        {
            if (dgvPrescriptions.CurrentRow?.DataBoundItem is Prescription prescription)
            {
                var result = MessageBox.Show($"Bạn có chắc chắn muốn xóa thuốc {prescription.TenThuoc}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    await _viewModel.RemovePrescriptionAsync(prescription);
                    _prescriptionsBindingSource.ResetBindings(false);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một đơn thuốc để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
