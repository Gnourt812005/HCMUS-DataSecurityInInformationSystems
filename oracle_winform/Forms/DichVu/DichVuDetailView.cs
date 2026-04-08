using oracle_winform.Services.DichVu;
using oracle_winform.ViewModels.DichVu;

namespace oracle_winform.Forms.DichVu
{
    public partial class DichVuDetailView : Form
    {
        private readonly DichVuDetailViewModel _viewModel;
        private readonly int _maHsba;
        private readonly string _loaiDv;
        private readonly DateTime _ngayDv;

        public DichVuDetailView(MockDichVuService service, int maHsba, string loaiDv, DateTime ngayDv)
        {
            InitializeComponent();

            _viewModel = new DichVuDetailViewModel(service);
            _viewModel.ErrorOccurred += OnError;

            _maHsba = maHsba;
            _loaiDv = loaiDv;
            _ngayDv = ngayDv;

            Shown += DichVuDetailView_Shown;
        }

        private async void DichVuDetailView_Shown(object? sender, EventArgs e)
        {
            await _viewModel.LoadAsync(_maHsba, _loaiDv, _ngayDv);
            BindData();
        }

        private void BindData()
        {
            lblMaHsbaValue.Text = _viewModel.MaHsba.ToString();
            lblLoaiDvValue.Text = _viewModel.LoaiDv;
            lblNgayDvValue.Text = _viewModel.NgayDv.ToString("dd/MM/yyyy");
            lblMaKtvValue.Text = _viewModel.MaKtv.ToString();
            txtKetQua.Text = _viewModel.KetQua;
        }

        private void BtnClose_Click(object? sender, EventArgs e)
        {
            Close();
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
