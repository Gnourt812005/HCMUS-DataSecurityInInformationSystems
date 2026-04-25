using oracle_winform.Services.Medical_history;
using oracle_winform.ViewModels.DichVu;

namespace oracle_winform.Forms.DichVu
{
    public partial class DichVuListView : Form
    {
        private readonly IHsbaDvService _service;
        private readonly DichVuListViewModel _viewModel;
        private readonly BindingSource _bindingSource = new();

        public DichVuListView(IHsbaDvService service)
        {
            InitializeComponent();

            _service = service;
            _viewModel = new DichVuListViewModel(_service);
            _viewModel.ErrorOccurred += OnError;

            _bindingSource.DataSource = _viewModel.Items;
            dgvDichVu.DataSource = _bindingSource;

            Shown += DichVuListView_Shown;
        }

        private async void DichVuListView_Shown(object? sender, EventArgs e)
        {
            await _viewModel.LoadAsync();
            _bindingSource.ResetBindings(false);
            UpdatePageInfo();
        }

        private async void BtnCreate_Click(object? sender, EventArgs e)
        {
            using var create = new DichVuCreateView();
            if (create.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            await _viewModel.InsertAsync(create.MaHsba, create.LoaiDv, create.NgayDv);
            _bindingSource.ResetBindings(false);
            UpdatePageInfo();
        }

        private void BtnViewDetail_Click(object? sender, EventArgs e)
        {
            OpenDetail();
        }

        private void DgvDichVu_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                OpenDetail();
            }
        }

        private async void BtnPreviousPage_Click(object? sender, EventArgs e)
        {
            await _viewModel.PreviousPageAsync();
            _bindingSource.ResetBindings(false);
            UpdatePageInfo();
        }

        private async void BtnNextPage_Click(object? sender, EventArgs e)
        {
            await _viewModel.NextPageAsync();
            _bindingSource.ResetBindings(false);
            UpdatePageInfo();
        }

        private void UpdatePageInfo()
        {
            lblPageInfo.Text = $"Page {_viewModel.CurrentPage} / {_viewModel.TotalPages}";
            btnPreviousPage.Enabled = _viewModel.CurrentPage > 1;
            btnNextPage.Enabled = _viewModel.CurrentPage < _viewModel.TotalPages;
        }

        private async void OpenDetail()
        {
            if (dgvDichVu.CurrentRow?.DataBoundItem is not DichVuListItemViewModel row)
            {
                MessageBox.Show("Vui lòng chọn một bản ghi dịch vụ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var detail = new DichVuDetailView(_service, row.MaHsba, row.LoaiDv, row.NgayDv);
            if (detail.ShowDialog(this) == DialogResult.OK)
            {
                await _viewModel.LoadAsync();
                _bindingSource.ResetBindings(false);
            }
        }

        private void OnError(object? sender, string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _viewModel.ErrorOccurred -= OnError;
            base.OnFormClosing(e);
        }
    }
}
