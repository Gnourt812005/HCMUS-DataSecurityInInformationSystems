using CommunityToolkit.Mvvm.ComponentModel;
using oracle_winform.Services.Medical_history;
using System.Collections.ObjectModel;

namespace oracle_winform.ViewModels.MedicalRecord
{
    public partial class MedicalRecordDetailViewModel : BaseViewModel
    {
        private readonly IMedicalHistoryService? _medicalHistoryService;

        [ObservableProperty]
        private int maHsba;

        [ObservableProperty]
        private int maBn;

        [ObservableProperty]
        private DateTime ngay;

        [ObservableProperty]
        private string? chanDoan;

        [ObservableProperty]
        private string? dieuTri;

        [ObservableProperty]
        private int maBs;

        [ObservableProperty]
        private string? maKhoa;

        [ObservableProperty]
        private string? ketLuan;

        [ObservableProperty]
        private ObservableCollection<MedicalRecordServiceItemViewModel> services = new();

        [ObservableProperty]
        private ObservableCollection<MedicalRecordPrescriptionItemViewModel> prescriptions = new();

        public event EventHandler<string>? ErrorOccurred;

        public MedicalRecordDetailViewModel(IMedicalHistoryService? medicalHistoryService = null)
        {
            _medicalHistoryService = medicalHistoryService;
            Title = "Chi tiết hồ sơ bệnh án";
        }

        public async Task LoadByIdAsync(int hsbaId)
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;

                if (_medicalHistoryService == null)
                {
                    throw new InvalidOperationException("Medical history service is not available.");
                }

                var record = await _medicalHistoryService.GetMedicalHistoryByIdAsync(hsbaId);
                if (record == null)
                {
                    throw new InvalidOperationException($"Medical record with id {hsbaId} was not found.");
                }

                MaHsba = record.MaHsba;
                MaBn = record.MaBn;
                Ngay = record.Ngay;
                ChanDoan = record.ChanDoan;
                DieuTri = record.DieuTri;
                MaBs = record.MaBs;
                MaKhoa = record.MaKhoa;
                KetLuan = record.KetLuan;

                Services.Clear();
                Prescriptions.Clear();
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Failed to load medical record detail: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        public async Task UpdateMedicalRecordAsync()
        {
            if (IsBusy) return;
            try
            {
                IsBusy = true;

                if (_medicalHistoryService == null)
                {
                    throw new InvalidOperationException("Medical history service is not available.");
                }

                await _medicalHistoryService.UpdateMedicalHistoryInfoAsync(
                    MaHsba,
                    MaBn,
                    Ngay,
                    ChanDoan,
                    DieuTri,
                    MaBs,
                    MaKhoa,
                    KetLuan);
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Failed to update medical record: {ex.Message}");
                throw;
            }
            finally
            {
                IsBusy = false;
            }
        }

        // --- Các phương thức xử lý Dịch vụ ---

        public async Task AddServiceAsync(MedicalRecordServiceItemViewModel service)
        {
            try
            {
                /* 
                 * TODO: Add actual API call to add the service
                 * example: await _medicalRecordService.AddMedicalRecordServiceAsync(MaHsba, service);
                 */
                await Task.Delay(100); // Mock network delay
                Services.Add(service);
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Failed to add service: {ex.Message}");
            }
        }

        public async Task RemoveServiceAsync(MedicalRecordServiceItemViewModel service)
        {
            try
            {
                /* 
                 * TODO: Add actual API call to delete the service
                 * example: await _medicalRecordService.DeleteMedicalRecordServiceAsync(MaHsba, service.LoaiDv, service.NgayDv);
                 */
                await Task.Delay(100); // Mock network delay
                Services.Remove(service);
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Failed to remove service: {ex.Message}");
            }
        }

        // --- Các phương thức xử lý Đơn thuốc ---

        public async Task AddPrescriptionAsync(MedicalRecordPrescriptionItemViewModel prescription)
        {
            try
            {
                /* 
                 * TODO: Add actual API call to add the prescription
                 * example: await _medicalRecordService.AddPrescriptionAsync(MaHsba, prescription);
                 */
                await Task.Delay(100); // Mock network delay
                Prescriptions.Add(prescription);
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Failed to add prescription: {ex.Message}");
            }
        }

        public async Task UpdatePrescriptionAsync(MedicalRecordPrescriptionItemViewModel prescription)
        {
            try
            {
                /* 
                 * TODO: Add actual API call to update the prescription
                 * example: await _medicalRecordService.UpdatePrescriptionAsync(MaHsba, prescription);
                 */
                await Task.Delay(100); // Mock network delay
                // UI automatically reflects changes if properties are observable or BindingSource is reset
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Failed to update prescription: {ex.Message}");
            }
        }

        public async Task RemovePrescriptionAsync(MedicalRecordPrescriptionItemViewModel prescription)
        {
            try
            {
                /* 
                 * TODO: Add actual API call to delete the prescription
                 * example: await _medicalRecordService.DeletePrescriptionAsync(MaHsba, prescription.TenThuoc, prescription.NgayDt);
                 */
                await Task.Delay(100); // Mock network delay
                Prescriptions.Remove(prescription);
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Failed to remove prescription: {ex.Message}");
            }
        }
    }

    // TODO: Replace this view model with the actual Domain Model (e.g., MedicalRecordService or HSBA_DV) in the future.
    public class MedicalRecordServiceItemViewModel
    {
        public string LoaiDv { get; set; } = string.Empty;
        public DateTime NgayDv { get; set; }
        public int MaKtv { get; set; }
        public string? KetQua { get; set; }
    }

    // TODO: Replace this view model with the actual Domain Model (e.g., Prescription or DON_THUOC) in the future.
    public class MedicalRecordPrescriptionItemViewModel
    {
        public DateTime NgayDt { get; set; }
        public string TenThuoc { get; set; } = string.Empty;
        public string? LieuDung { get; set; }
    }
}
