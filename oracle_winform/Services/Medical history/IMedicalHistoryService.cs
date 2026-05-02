using MedicalHistoryModel = oracle_winform.Models.Medical_history.MedicalHistory;
using MedicalHistoryListModel = oracle_winform.Models.Medical_history.MedicalHistoryList;
using System;
using System.Collections.Generic;
using System.Text;

namespace oracle_winform.Services.Medical_history
{
    public interface IMedicalHistoryService
    {
        Task<MedicalHistoryListModel> GetMedicalHistoryAsync(int page = 1, int pageSize = 20, string? search = null, string? date = null);
        Task<MedicalHistoryModel?> GetMedicalHistoryByIdAsync(int maHSBA);
        Task UpdateMedicalHistoryInfoAsync(int maHSBA, string? chanDoan, string? dieuTri, string? ketLuan);
        Task DeleteMedicalHistoryAsync(int maHSBA, bool force = false);
        Task<int> InsertMedicalHistoryAsync(int maBn, DateTime ngay, string? chanDoan, string? dieuTri, int maBs, string? maKhoa, string? ketLuan);
        Task AllocateDoctorAsync(int maHsba, int maBs, string maKhoa);
    }
}
