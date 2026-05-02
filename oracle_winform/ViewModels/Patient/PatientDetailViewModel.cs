using CommunityToolkit.Mvvm.ComponentModel;
using oracle_winform.Services.Patient;

namespace oracle_winform.ViewModels.Patient
{
    public partial class PatientDetailViewModel : BaseViewModel
    {
        private readonly IPatientService _patientService;
        private oracle_winform.Models.Patient.Patient? _originalPatient;

        [ObservableProperty]
        private int maBn;

        [ObservableProperty]
        private string tenBn = string.Empty;

        [ObservableProperty]
        private string phai = string.Empty;

        [ObservableProperty]
        private DateTime ngaySinh;

        [ObservableProperty]
        private string cccd = string.Empty;

        [ObservableProperty]
        private string? soNha;

        [ObservableProperty]
        private string? tenDuong;

        [ObservableProperty]
        private string? quanHuyen;

        [ObservableProperty]
        private string? tinhTp;

        [ObservableProperty]
        private string? tienSuBenh;

        [ObservableProperty]
        private string? tienSuBenhGd;

        [ObservableProperty]
        private string? diUngThuoc;

        public event EventHandler<string>? ErrorOccurred;

        public PatientDetailViewModel(IPatientService patientService)
        {
            _patientService = patientService;
            Title = "Chi tiêt bệnh nhân";
        }

        public async Task LoadByIdAsync(int patientId)
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;

                var patient = await _patientService.GetPatientByIdAsync(patientId);
                if (patient == null)
                {
                    ErrorOccurred?.Invoke(this, $"Patient {patientId} not found");
                    return;
                }

                _originalPatient = patient;

                MaBn = patient.MaBn;
                TenBn = patient.TenBn;
                Phai = patient.Phai;
                NgaySinh = patient.NgaySinh;
                Cccd = patient.Cccd;
                SoNha = patient.SoNha;
                TenDuong = patient.TenDuong;
                QuanHuyen = patient.QuanHuyen;
                TinhTp = patient.TinhTp;
                TienSuBenh = patient.TienSuBenh;
                TienSuBenhGd = patient.TienSuBenhGd;
                DiUngThuoc = patient.DiUngThuoc;
                _originalPatient = patient;
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Failed to load patient detail: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        public void RevertChanges()
        {
            if (_originalPatient == null) return;

            TenBn = _originalPatient.TenBn;
            Phai = _originalPatient.Phai;
            NgaySinh = _originalPatient.NgaySinh;
            Cccd = _originalPatient.Cccd;
            SoNha = _originalPatient.SoNha;
            TenDuong = _originalPatient.TenDuong;
            QuanHuyen = _originalPatient.QuanHuyen;
            TinhTp = _originalPatient.TinhTp;
            TienSuBenh = _originalPatient.TienSuBenh;
            TienSuBenhGd = _originalPatient.TienSuBenhGd;
            DiUngThuoc = _originalPatient.DiUngThuoc;
        }

        public async Task UpdatePatientAsync()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;

                await _patientService.UpdatePatientInfoAsync(
                    maBn: MaBn,
                    tenBn: GetValueIfChanged(TenBn, _originalPatient?.TenBn),
                    phai: Phai != _originalPatient?.Phai ? (Phai == "Nam" ? 1 : 0) : (int?)null,
                    ngaySinh: GetValueIfChanged(NgaySinh, _originalPatient?.NgaySinh),
                    cccd: GetValueIfChanged(Cccd, _originalPatient?.Cccd),
                    soNha: GetValueIfChanged(SoNha, _originalPatient?.SoNha),
                    tenDuong: GetValueIfChanged(TenDuong, _originalPatient?.TenDuong),
                    quanHuyen: GetValueIfChanged(QuanHuyen, _originalPatient?.QuanHuyen),
                    tinhTp: GetValueIfChanged(TinhTp, _originalPatient?.TinhTp),
                    tienSuBenh: GetValueIfChanged(TienSuBenh, _originalPatient?.TienSuBenh),
                    tienSuBenhGd: GetValueIfChanged(TienSuBenhGd, _originalPatient?.TienSuBenhGd),
                    diUngThuoc: GetValueIfChanged(DiUngThuoc, _originalPatient?.DiUngThuoc)
                );

                // Update original patient with current values after success
                if (_originalPatient != null)
                {
                    _originalPatient.TenBn = TenBn;
                    _originalPatient.Phai = Phai;
                    _originalPatient.NgaySinh = NgaySinh;
                    _originalPatient.Cccd = Cccd;
                    _originalPatient.SoNha = SoNha;
                    _originalPatient.TenDuong = TenDuong;
                    _originalPatient.QuanHuyen = QuanHuyen;
                    _originalPatient.TinhTp = TinhTp;
                    _originalPatient.TienSuBenh = TienSuBenh;
                    _originalPatient.TienSuBenhGd = TienSuBenhGd;
                    _originalPatient.DiUngThuoc = DiUngThuoc;
                }
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Failed to update patient: {ex.Message}");
                throw;
            }
            finally
            {
                IsBusy = false;
            }
        }
        
        private string? GetValueIfChanged(string? currentValue, string? originalValue)
        {
            // If the value has changed, return the current value.
            // If it hasn't changed, return null so the database COALESCE keeps the old value.
            // Note: treat empty string same as null for address/history fields
            string? normalizedCurrent = string.IsNullOrWhiteSpace(currentValue) ? null : currentValue;
            string? normalizedOriginal = string.IsNullOrWhiteSpace(originalValue) ? null : originalValue;

            return normalizedCurrent == normalizedOriginal ? null : normalizedCurrent;
        }

        private DateTime? GetValueIfChanged(DateTime currentValue, DateTime? originalValue)
        {
            if (originalValue == null) return currentValue;
            
            // Compare only date part if needed, or full datetime
            return currentValue.Date == originalValue.Value.Date ? null : currentValue;
        }
    }
}
