using PatientListModel = oracle_winform.Models.Patient.PatientList;
using PatientModel = oracle_winform.Models.Patient.Patient;

namespace oracle_winform.Services.Patient
{
    public interface IPatientService
    {
        Task<PatientListModel> GetPatientsAsync(int page = 1, int pageSize = 20, string? search = null);
        Task<PatientModel?> GetPatientByIdAsync(int maBn);
        Task UpdatePatientInfoAsync(int maBn, string? soNha, string? tenDuong, string? quanHuyen, string? tinhTp);
        Task DeletePatientAsync(int maBn, bool force = false);
    }
}
