using PatientListModel = oracle_winform.Models.Patient.PatientList;
using PatientModel = oracle_winform.Models.Patient.Patient;

namespace oracle_winform.Services.Patient
{
    public interface IPatientService
    {
        Task<PatientListModel> GetPatientsAsync(int page = 1, int pageSize = 20, string? search = null);
        Task<PatientModel?> GetPatientByIdAsync(int maBn);
        Task CreatePatientAsync(string identifier, string password, string? tenBn = null, int? phai = null, DateTime? ngaySinh = null, string? soNha = null, string? tenDuong = null, string? quanHuyen = null, string? tinhTp = null);
        Task UpdatePatientInfoAsync(int maBn, string? tenBn = null, int? phai = null, DateTime? ngaySinh = null, string? cccd = null, string? soNha = null, string? tenDuong = null, string? quanHuyen = null, string? tinhTp = null, string? tienSuBenh = null, string? tienSuBenhGd = null, string? diUngThuoc = null);
        Task DeletePatientAsync(int maBn, bool force = false);
    }
}
