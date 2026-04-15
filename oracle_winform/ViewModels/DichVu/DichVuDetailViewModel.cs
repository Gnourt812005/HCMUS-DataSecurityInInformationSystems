using CommunityToolkit.Mvvm.ComponentModel;
using oracle_winform.Services.DichVu;

namespace oracle_winform.ViewModels.DichVu
{
    public partial class DichVuDetailViewModel : BaseViewModel
    {
        private readonly MockDichVuService _service;

        [ObservableProperty] private int maHsba;
        [ObservableProperty] private string loaiDv = string.Empty;
        [ObservableProperty] private DateTime ngayDv;
        [ObservableProperty] private int maKtv;
        [ObservableProperty] private string ketQua = string.Empty;

        public event EventHandler<string>? ErrorOccurred;

        public DichVuDetailViewModel(MockDichVuService service)
        {
            _service = service;
            Title = "Chi tiết dịch vụ";
        }

        public async Task LoadAsync(int maHsbaValue, string loaiDvValue, DateTime ngayDvValue)
        {
            try
            {
                var item = await _service.GetByKeyAsync(maHsbaValue, loaiDvValue, ngayDvValue);
                if (item == null)
                {
                    ErrorOccurred?.Invoke(this, "Không tìm thấy bản ghi dịch vụ.");
                    return;
                }

                MaHsba = item.MaHsba;
                LoaiDv = item.LoaiDv;
                NgayDv = item.NgayDv;
                MaKtv = item.MaKtv;
                KetQua = item.KetQua;
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Failed to load service detail: {ex.Message}");
            }
        }
    }
}
