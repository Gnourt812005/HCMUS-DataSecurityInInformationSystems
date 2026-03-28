using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace oracle_winform.ViewModels.MedicalRecord
{
    public partial class MedicalRecordListViewModel : BaseViewModel
    {
        /*
        // TODO: Inject your service here later
        private readonly IMedicalRecordService _medicalRecordService;
        */

        [ObservableProperty]
        private ObservableCollection<MedicalRecordListItemViewModel> medicalRecords = new();

        [ObservableProperty]
        private MedicalRecordListItemViewModel? selectedMedicalRecord;

        [ObservableProperty]
        private int currentPage = 1;

        [ObservableProperty]
        private int totalPages = 1;

        [ObservableProperty]
        private int pageSize = 20;

        [ObservableProperty]
        private int totalItems = 0;

        public event EventHandler<string>? ErrorOccurred;

        public MedicalRecordListViewModel(/* IMedicalRecordService medicalRecordService */)
        {
            // _medicalRecordService = medicalRecordService;
            Title = "Danh sách hồ sơ bệnh án";
        }

        public async Task LoadMedicalRecordsAsync()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;
                
                /*
                // TODO: Uncomment and use the service when available
                var pageData = await _medicalRecordService.GetMedicalRecordsAsync(CurrentPage, PageSize);
                MedicalRecords.Clear();
                foreach (var item in pageData.Items)
                {
                    MedicalRecords.Add(new MedicalRecordListItemViewModel
                    {
                        MaHsba = item.MaHsba,
                        MaBn = item.MaBn,
                        Ngay = item.Ngay,
                        ChanDoan = item.ChanDoan,
                        DieuTri = item.DieuTri,
                        MaBs = item.MaBs,
                        MaKhoa = item.MaKhoa,
                        KetLuan = item.KetLuan
                    });
                }
                TotalItems = pageData.Pagination.TotalItems;
                TotalPages = pageData.Pagination.TotalPages;
                */

                // TODO: Tương lai sẽ replace mock data này bằng dữ liệu Model/Entity thật (ví dụ: HSBA) từ database
                // Mock data
                MedicalRecords.Clear();
                MedicalRecords.Add(new MedicalRecordListItemViewModel { MaHsba = 1, MaBn = 101, Ngay = DateTime.Now.AddDays(-10), ChanDoan = "Sốt siêu vi", DieuTri = "Thuốc hạ sốt", MaBs = 201, MaKhoa = "K01", KetLuan = "Ổn định" });
                MedicalRecords.Add(new MedicalRecordListItemViewModel { MaHsba = 2, MaBn = 102, Ngay = DateTime.Now.AddDays(-5), ChanDoan = "Viêm họng", DieuTri = "Kháng sinh", MaBs = 202, MaKhoa = "K02", KetLuan = "Theo dõi" });
                
                TotalItems = 2;
                TotalPages = 1;
                
                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Failed to load medical records: {ex.Message}");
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
                await LoadMedicalRecordsAsync();
            }
        }

        public async Task PreviousPageAsync()
        {
            if (CurrentPage > 1)
            {
                CurrentPage--;
                await LoadMedicalRecordsAsync();
            }
        }

        // TODO: Cập nhật hàm này để nhận Model thực tế thay vì các tham số rời rạc và gọi Service lưu vào Database
        public Task CreateMedicalRecordAsync(int maBn, DateTime ngay, string? chanDoan, string? dieuTri, int maBs, string maKhoa, string? ketLuan)
        {
            ErrorOccurred?.Invoke(this, "Create Medical Record API is not implemented yet in real service.");
            return Task.CompletedTask;
        }
    }

    // TODO: Replace this view model with the actual Domain Model (e.g., MedicalRecord or HSBA) in the future.
    public class MedicalRecordListItemViewModel
    {
        public int MaHsba { get; set; }
        public int MaBn { get; set; }
        public DateTime Ngay { get; set; }
        public string? ChanDoan { get; set; }
        public string? DieuTri { get; set; }
        public int MaBs { get; set; }
        public string? MaKhoa { get; set; }
        public string? KetLuan { get; set; }
    }
}
