using PrescriptionListModel = oracle_winform.Models.Prescription.PrescriptionList;
using PrescriptionModel = oracle_winform.Models.Prescription.Prescription;

namespace oracle_winform.Services.Prescription
{
    public interface IPrescriptionService
    {
        Task<PrescriptionListModel> GetPrescriptionsAsync(int maHsba, int page = 1, int pageSize = 20, string? search = null, string? date = null);
        Task<PrescriptionModel?> GetPrescriptionByKeyAsync(int maHsba, DateTime ngayDt, string tenThuoc);
        Task InsertPrescriptionAsync(PrescriptionModel prescription);
        Task UpdatePrescriptionAsync(PrescriptionModel prescription, DateTime ngayDtOld, string tenThuocOld);
        Task DeletePrescriptionAsync(int maHsba, DateTime ngayDt, string tenThuoc);
    }
}
