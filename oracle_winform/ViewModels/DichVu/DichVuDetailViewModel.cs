using CommunityToolkit.Mvvm.ComponentModel;
using oracle_winform.Services.Medical_history;

namespace oracle_winform.ViewModels.DichVu
{
    public partial class DichVuDetailViewModel : BaseViewModel
    {
        private readonly IHsbaDvService _service;

        [ObservableProperty] private int maHsba;
        [ObservableProperty] private string loaiDv = string.Empty;
        [ObservableProperty] private DateTime ngayDv;
        [ObservableProperty] private int maKtv;
        [ObservableProperty] private string ketQua = string.Empty;

        public event EventHandler<string>? ErrorOccurred;

        public DichVuDetailViewModel(IHsbaDvService service)
        {
            _service = service;
            Title = "Chi tiết dịch vụ";
        }

        public async Task LoadAsync(int maHsbaValue, string loaiDvValue, DateTime ngayDvValue)
        {
            try
            {
                IsBusy = true;
                var items = await _service.GetHsbaDvDetailAsync(maHsbaValue);
                var item = items.FirstOrDefault(x => 
                    x.LoaiDv == loaiDvValue && 
                    x.NgayDv.Date == ngayDvValue.Date);
                
                if (item == null)
                {
                    ErrorOccurred?.Invoke(this, "Không tìm thấy bản ghi dịch vụ.");
                    return;
                }

                MaHsba = item.MaHsba;
                LoaiDv = item.LoaiDv ?? string.Empty;
                NgayDv = item.NgayDv;
                MaKtv = item.MaKtv ?? 0;
                KetQua = item.KetQua ?? string.Empty;
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Failed to load service detail: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        public async Task UpdateKetQuaAsync()
        {
            try
            {
                IsBusy = true;
                await _service.UpdateKetQuaHsbaDvAsync(MaHsba, LoaiDv, NgayDv, KetQua);
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Failed to update service result: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
