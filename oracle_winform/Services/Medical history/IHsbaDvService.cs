using System;
using System.Threading.Tasks;

using MedicalHistoryServiceListModel = oracle_winform.Models.Medical_history.MedicalHistoryServiceList;
using MedicalHistoryServiceModel = oracle_winform.Models.Medical_history.MedicalHistoryService;

namespace oracle_winform.Services.Medical_history
{
    public interface IHsbaDvService
    {
        Task<MedicalHistoryServiceListModel> GetHsbaDvKtvAsync(int page = 1, int pageSize = 20, string? search = null);
        Task UpdateKetQuaHsbaDvAsync(int maHsba, string loaiDv, DateTime ngayDv, string ketQua);
        Task UpdateMaKtvHsbaDvAsync(int maHsba, string loaiDv, DateTime ngayDv, int maKtv);
        Task<List<MedicalHistoryServiceModel>> GetHsbaDvDetailAsync(int maHsba);
        Task InsertHsbaDvAsync(int maHsba, string loaiDv, DateTime ngayDv, int? maKtv = null);
        Task DeleteHsbaDvAsync(int maHsba, string loaiDv, DateTime ngayDv);
    }
}