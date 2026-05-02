using oracle_winform.Services.Patient;
using oracle_winform.ViewModels.Patient;

namespace oracle_winform.Forms.Patient
{
    public partial class PatientDetailView : Form
    {
        private readonly PatientDetailViewModel _viewModel;
        private readonly int _patientId;
        private bool _isEditMode = false;

        public PatientDetailView(int patientId, IPatientService patientService)
        {
            InitializeComponent();

            _patientId = patientId;
            _viewModel = new PatientDetailViewModel(patientService);
            _viewModel.ErrorOccurred += OnErrorOccurred;

            Shown += PatientDetailView_Shown;
        }

        private async void PatientDetailView_Shown(object? sender, EventArgs e)
        {
            await _viewModel.LoadByIdAsync(_patientId);
            BindData();
            SetEditMode(false);
        }

        private void BindData()
        {
            lblMaBnValue.Text = _viewModel.MaBn.ToString();
            txtTenBn.Text = _viewModel.TenBn;
            cmbPhai.SelectedItem = _viewModel.Phai;
            dtpNgaySinh.Value = _viewModel.NgaySinh > dtpNgaySinh.MinDate ? _viewModel.NgaySinh : dtpNgaySinh.MinDate;
            txtCccd.Text = _viewModel.Cccd;
            txtSoNha.Text = _viewModel.SoNha ?? string.Empty;
            txtTenDuong.Text = _viewModel.TenDuong ?? string.Empty;
            txtQuanHuyen.Text = _viewModel.QuanHuyen ?? string.Empty;
            txtTinhTp.Text = _viewModel.TinhTp ?? string.Empty;
            txtTienSuBenh.Text = _viewModel.TienSuBenh ?? string.Empty;
            txtTienSuBenhGd.Text = _viewModel.TienSuBenhGd ?? string.Empty;
            txtDiUngThuoc.Text = _viewModel.DiUngThuoc ?? string.Empty;
        }

        private void SetEditMode(bool isEdit)
        {
            _isEditMode = isEdit;

            // Make textboxes editable/readonly based on edit mode
            txtTenBn.ReadOnly = !isEdit;
            cmbPhai.Enabled = isEdit;
            dtpNgaySinh.Enabled = isEdit;
            txtCccd.ReadOnly = !isEdit;
            txtSoNha.ReadOnly = !isEdit;
            txtTenDuong.ReadOnly = !isEdit;
            txtQuanHuyen.ReadOnly = !isEdit;
            txtTinhTp.ReadOnly = !isEdit;
            txtTienSuBenh.ReadOnly = !isEdit;
            txtTienSuBenhGd.ReadOnly = !isEdit;
            txtDiUngThuoc.ReadOnly = !isEdit;

            // Show/hide buttons based on edit mode
            if (isEdit)
            {
                btnEdit.Text = "Cancel";
                btnEdit.BackColor = Color.FromArgb(220, 53, 69); // Red for cancel
            }
            else
            {
                btnEdit.Text = "Edit";
                btnEdit.BackColor = Color.FromArgb(0, 102, 204); // Blue for edit
            }

            btnSave.Visible = isEdit;
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (_isEditMode)
            {
                // Cancel edit mode
                _viewModel.RevertChanges();
                BindData();
                SetEditMode(false);
            }
            else
            {
                // Enter edit mode
                SetEditMode(true);
            }
        }

        private async void BtnSave_Click(object? sender, EventArgs e)
        {
            try
            {
                // Update ViewModel with form values
                _viewModel.TenBn = txtTenBn.Text;
                _viewModel.Phai = cmbPhai.SelectedItem?.ToString() ?? string.Empty;
                _viewModel.NgaySinh = dtpNgaySinh.Value;
                _viewModel.Cccd = txtCccd.Text;
                _viewModel.SoNha = txtSoNha.Text;
                _viewModel.TenDuong = txtTenDuong.Text;
                _viewModel.QuanHuyen = txtQuanHuyen.Text;
                _viewModel.TinhTp = txtTinhTp.Text;
                _viewModel.TienSuBenh = txtTienSuBenh.Text;
                _viewModel.TienSuBenhGd = txtTienSuBenhGd.Text;
                _viewModel.DiUngThuoc = txtDiUngThuoc.Text;

                // Call update
                await _viewModel.UpdatePatientAsync();

                MessageBox.Show("Cập nhật thông tin bệnh nhân thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                SetEditMode(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Cập nhật thất bại: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
