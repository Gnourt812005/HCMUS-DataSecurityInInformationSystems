using CommunityToolkit.Mvvm.ComponentModel;
using oracle_winform.Services.Patient;

namespace oracle_winform.ViewModels.Patient
{
    public partial class PatientDetailViewModel : BaseViewModel
    {
        private readonly MockPatientService _mockPatientService;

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

        public PatientDetailViewModel(MockPatientService mockPatientService)
        {
            _mockPatientService = mockPatientService;
            Title = "Chi ti?t b?nh nhân";
        }

        public async Task LoadByIdAsync(int patientId)
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;

                var patient = await _mockPatientService.GetPatientByIdAsync(patientId);
                if (patient == null)
                {
                    ErrorOccurred?.Invoke(this, $"Patient {patientId} not found");
                    return;
                }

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
    }
}
