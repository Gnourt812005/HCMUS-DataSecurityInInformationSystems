using CommunityToolkit.Mvvm.ComponentModel;
using oracle_winform.Services.Medical_history;
using oracle_winform.Models.Medical_history;
using System.Collections.ObjectModel;

namespace oracle_winform.ViewModels.MedicalRecord
{
    public partial class MedicalRecordListViewModel : BaseViewModel
    {
        private readonly IMedicalHistoryService? _medicalHistoryService;

        [ObservableProperty]
        private ObservableCollection<MedicalHistory> medicalRecords = new();

        [ObservableProperty]
        private MedicalHistory? selectedMedicalRecord;

        [ObservableProperty]
        private int currentPage = 1;

        [ObservableProperty]
        private int totalPages = 1;

        [ObservableProperty]
        private int pageSize = 20;

        [ObservableProperty]
        private int totalItems = 0;

        public event EventHandler<string>? ErrorOccurred;

        public MedicalRecordListViewModel(IMedicalHistoryService? medicalHistoryService = null)
        {
            _medicalHistoryService = medicalHistoryService;
            Title = "Danh sách hồ sơ bệnh án";
        }

        public async Task LoadMedicalRecordsAsync(bool force = false)
        {
            if (IsBusy && !force) return;

            try
            {
                IsBusy = true;
                
                if (_medicalHistoryService == null)
                {
                    throw new InvalidOperationException("Medical history service is not available.");
                }

                var pageData = await _medicalHistoryService.GetMedicalHistoryAsync(CurrentPage, PageSize);

                MedicalRecords.Clear();
                foreach (var item in pageData.Items)
                {
                    MedicalRecords.Add(new MedicalHistory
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

        public async Task CreateMedicalRecordAsync(int maBn, DateTime ngay, string? chanDoan, string? dieuTri, int maBs, string maKhoa, string? ketLuan)
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;

                if (_medicalHistoryService == null)
                {
                    throw new InvalidOperationException("Medical history service is not available.");
                }

                await _medicalHistoryService.InsertMedicalHistoryAsync(maBn, ngay, chanDoan, dieuTri, maBs, maKhoa, ketLuan);
                await LoadMedicalRecordsAsync(force: true);
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Failed to create medical record: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        public async Task<bool> AllocateDoctorAsync(int maHsba, int maBs, string maKhoa)
        {
            if (IsBusy) return false;

            try
            {
                IsBusy = true;

                if (_medicalHistoryService == null)
                {
                    throw new InvalidOperationException("Medical history service is not available.");
                }

                await _medicalHistoryService.AllocateDoctorAsync(maHsba, maBs, maKhoa);
                await LoadMedicalRecordsAsync(force: true);
                return true;
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Failed to allocate doctor: {ex.Message}");
                return false;
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
