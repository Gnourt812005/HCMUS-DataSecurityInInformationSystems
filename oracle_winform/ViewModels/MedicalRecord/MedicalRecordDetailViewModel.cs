using CommunityToolkit.Mvvm.ComponentModel;
using MedicalHistoryServiceModel = oracle_winform.Models.Medical_history.MedicalHistoryService;
using PrescriptionModel = oracle_winform.Models.Prescription.Prescription;
using oracle_winform.Services.Medical_history;
using oracle_winform.Services.Prescription;
using System.Collections.ObjectModel;

namespace oracle_winform.ViewModels.MedicalRecord
{
    public partial class MedicalRecordDetailViewModel : BaseViewModel
    {
        private readonly IMedicalHistoryService? _medicalHistoryService;
        private readonly IHsbaDvService? _hsbaDvService;
        private readonly IPrescriptionService? _prescriptionService;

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
        private ObservableCollection<MedicalHistoryServiceModel> services = new();

        [ObservableProperty]
        private ObservableCollection<PrescriptionModel> prescriptions = new();

        public event EventHandler<string>? ErrorOccurred;

        public MedicalRecordDetailViewModel(
            IMedicalHistoryService? medicalHistoryService = null,
            IHsbaDvService? hsbaDvService = null,
            IPrescriptionService? prescriptionService = null)
        {
            _medicalHistoryService = medicalHistoryService;
            _hsbaDvService = hsbaDvService;
            _prescriptionService = prescriptionService;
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

                // TODO: Implement actual API call to load services for the medical record

                if (_prescriptionService != null)
                {
                    var prescriptionsResult = await _prescriptionService.GetPrescriptionsAsync(MaHsba, page: 1, pageSize: 500);
                    foreach (var item in prescriptionsResult.Items)
                    {
                        Prescriptions.Add(item);
                    }
                }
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

        public async Task AddServiceAsync(MedicalHistoryServiceModel service)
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

        public async Task RemoveServiceAsync(MedicalHistoryServiceModel service)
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

        public async Task AddPrescriptionAsync(PrescriptionModel prescription)
        {
            try
            {
                prescription.MaHsba = MaHsba;
                if (_prescriptionService != null)
                {
                    await _prescriptionService.InsertPrescriptionAsync(prescription);
                }
                Prescriptions.Add(prescription);
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Failed to add prescription: {ex.Message}");
            }
        }

        public async Task UpdatePrescriptionAsync(PrescriptionModel prescription)
        {
            try
            {
                prescription.MaHsba = MaHsba;
                if (_prescriptionService != null)
                {
                    await _prescriptionService.UpdatePrescriptionAsync(prescription);
                }
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Failed to update prescription: {ex.Message}");
            }
        }

        public async Task RemovePrescriptionAsync(PrescriptionModel prescription)
        {
            try
            {
                if (_prescriptionService != null)
                {
                    await _prescriptionService.DeletePrescriptionAsync(MaHsba, prescription.NgayDt, prescription.TenThuoc);
                }
                Prescriptions.Remove(prescription);
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Failed to remove prescription: {ex.Message}");
            }
        }
    }
}
