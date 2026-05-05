using oracle_winform.Services.Medical_history;
using oracle_winform.ViewModels.DichVu;

namespace oracle_winform.Forms.DichVu
{
    public partial class DichVuDetailView : Form
    {
        private readonly DichVuDetailViewModel _viewModel;
        private readonly DichVuListItemViewModel _item;
        private bool _isEditMode = false;

        public DichVuDetailView(IHsbaDvService service, DichVuListItemViewModel item)
        {
            InitializeComponent();

            _viewModel = new DichVuDetailViewModel(service);
            _viewModel.ErrorOccurred += OnError;

            _item = item;

            Shown += DichVuDetailView_Shown;
        }

        private void DichVuDetailView_Shown(object? sender, EventArgs e)
        {
            _viewModel.Load(_item);
            BindData();
        }

        private void BindData()
        {
            lblMaHsbaValue.Text = _viewModel.MaHsba.ToString();
            lblLoaiDvValue.Text = _viewModel.LoaiDv;
            lblNgayDvValue.Text = _viewModel.NgayDv.ToString("dd/MM/yyyy");
            numMaKtv.Value = _viewModel.MaKtv;
            txtKetQua.Text = _viewModel.KetQua;
        }

        private void ToggleEditMode()
        {
            _isEditMode = !_isEditMode;

            btnEdit.Text = _isEditMode ? "Cancel" : "Edit";
            btnEdit.BackColor = _isEditMode ? Color.Gray : Color.FromArgb(0, 120, 215);

            numMaKtv.Enabled = _isEditMode;
            txtKetQua.ReadOnly = !_isEditMode;

            btnSaveMaKtv.Visible = _isEditMode;
            btnSaveKetQua.Visible = _isEditMode;

            if (!_isEditMode)
            {
                // Revert changes if cancelled by re-binding from the ViewModel
                BindData();
            }
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            ToggleEditMode();
        }

        private async void BtnSaveMaKtv_Click(object? sender, EventArgs e)
        {
            try
            {
                int newVal = (int)numMaKtv.Value;
                _viewModel.MaKtv = newVal;
                await _viewModel.UpdateMaKtvAsync();
                MessageBox.Show("Cập nhật mã KTV thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK; 
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Cập nhật thất bại: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // On failure, numMaKtv stays editable so user can try again or cancel
            }
        }

        private async void BtnSaveKetQua_Click(object? sender, EventArgs e)
        {
            try
            {
                string newKetQua = txtKetQua.Text;
                _viewModel.KetQua = newKetQua;
                await _viewModel.UpdateKetQuaAsync();
                MessageBox.Show("Cập nhật kết quả dịch vụ thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Cập nhật thất bại: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnClose_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void OnError(object? sender, string message)
        {
            // Already handled by local try-catch, but keeping for other potential service errors
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _viewModel.ErrorOccurred -= OnError;
            base.OnFormClosing(e);
        }
    }
}
