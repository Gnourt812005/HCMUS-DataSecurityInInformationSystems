using CommunityToolkit.Mvvm.ComponentModel;
using oracle_winform.Services.DichVu;
using System.Collections.ObjectModel;

namespace oracle_winform.ViewModels.DichVu
{
    public partial class DichVuListViewModel : BaseViewModel
    {
        private readonly MockDichVuService _service;

        [ObservableProperty]
        private ObservableCollection<DichVuListItemViewModel> items = new();

        [ObservableProperty]
        private int currentPage = 1;

        [ObservableProperty]
        private int totalPages = 1;

        [ObservableProperty]
        private int pageSize = 20;

        public event EventHandler<string>? ErrorOccurred;

        public DichVuListViewModel(MockDichVuService service)
        {
            _service = service;
            Title = "D?ch v?";
        }

        public async Task LoadAsync()
        {
            try
            {
                var (rows, pagination) = await _service.GetPagedAsync(CurrentPage, PageSize);
                Items.Clear();
                foreach (var row in rows)
                {
                    Items.Add(new DichVuListItemViewModel
                    {
                        MaHsba = row.MaHsba,
                        LoaiDv = row.LoaiDv,
                        NgayDv = row.NgayDv,
                        MaKtv = row.MaKtv,
                        KetQua = row.KetQua
                    });
                }

                TotalPages = pagination.TotalPages;
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Failed to load services: {ex.Message}");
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

        public async Task CreateAsync(int maHsba, string loaiDv, DateTime ngayDv, int maKtv, string ketQua)
        {
            await _service.CreateAsync(new DichVuMockModel
            {
                MaHsba = maHsba,
                LoaiDv = loaiDv,
                NgayDv = ngayDv,
                MaKtv = maKtv,
                KetQua = ketQua
            });

            await LoadAsync();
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
