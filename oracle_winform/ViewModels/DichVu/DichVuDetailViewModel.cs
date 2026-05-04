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

        public void Load(DichVuListItemViewModel item)
        {
            if (item == null)
            {
                ErrorOccurred?.Invoke(this, "Dữ liệu dịch vụ không hợp lệ.");
                return;
            }

            MaHsba = item.MaHsba;
            LoaiDv = item.LoaiDv ?? string.Empty;
            NgayDv = item.NgayDv;
            MaKtv = item.MaKtv;
            KetQua = item.KetQua ?? string.Empty;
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
                throw;
            }
            finally
            {
                IsBusy = false;
            }
        }
        public async Task UpdateMaKtvAsync()
        {
            try
            {
                IsBusy = true;
                await _service.UpdateMaKtvHsbaDvAsync(MaHsba, LoaiDv, NgayDv, MaKtv);
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Failed to update technician: {ex.Message}");
                throw;
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
