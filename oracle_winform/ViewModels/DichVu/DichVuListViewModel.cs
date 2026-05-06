using CommunityToolkit.Mvvm.ComponentModel;
using oracle_winform.Services.Medical_history;
using System.Collections.ObjectModel;

namespace oracle_winform.ViewModels.DichVu
{
    public partial class DichVuListViewModel : BaseViewModel
    {
        private readonly IHsbaDvService _service;

        [ObservableProperty]
        private ObservableCollection<DichVuListItemViewModel> items = new();

        [ObservableProperty]
        private int currentPage = 1;

        [ObservableProperty]
        private int totalPages = 1;

        [ObservableProperty]
        private int pageSize = 20;

        [ObservableProperty]
        private string searchText = string.Empty;

        public event EventHandler<string>? ErrorOccurred;

        public DichVuListViewModel(IHsbaDvService service)
        {
            _service = service;
            Title = "Dịch vụ";
        }

        public async Task LoadAsync()
        {
            try
            {
                IsBusy = true;
                var result = await _service.GetHsbaDvKtvAsync(CurrentPage, PageSize, SearchText);
                
                Items.Clear();
                foreach (var item in result.Items)
                {
                    Items.Add(new DichVuListItemViewModel
                    {
                        MaHsba = item.MaHsba,
                        LoaiDv = item.LoaiDv ?? string.Empty,
                        NgayDv = item.NgayDv,
                        MaKtv = item.MaKtv ?? 0,
                        KetQua = item.KetQua ?? string.Empty
                    });
                }

                TotalPages = result.Pagination.TotalPages;
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Failed to load services: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        public async Task NextPageAsync()
        {
            if (CurrentPage < TotalPages)
            {
                CurrentPage++;
                await LoadAsync();
            }
        }

        public async Task PreviousPageAsync()
        {
            if (CurrentPage > 1)
            {
                CurrentPage--;
                await LoadAsync();
            }
        }

        public async Task InsertAsync(int maHsba, string loaiDv, DateTime ngayDv, int? maKtv = null)
        {
            try
            {
                IsBusy = true;
                await _service.InsertHsbaDvAsync(maHsba, loaiDv, ngayDv, maKtv);
                await LoadAsync();
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Failed to insert service: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        public async Task DeleteAsync(int maHsba, string loaiDv, DateTime ngayDv)
        {
            try
            {
                IsBusy = true;
                await _service.DeleteHsbaDvAsync(maHsba, loaiDv, ngayDv);
                await LoadAsync();
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Failed to delete service: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }

    public class DichVuListItemViewModel
    {
        public int MaHsba { get; set; }
        public string LoaiDv { get; set; } = string.Empty;
        public DateTime NgayDv { get; set; }
        public int MaKtv { get; set; }
        public string KetQua { get; set; } = string.Empty;
    }
}
