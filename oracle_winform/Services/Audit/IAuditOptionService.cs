using AuditOptionListModel = oracle_winform.Models.Audit.AuditOptionList;
using AuditTrailListModel = oracle_winform.Models.Audit.AuditTrailList;
using FGAAuditTrailListModel = oracle_winform.Models.Audit.FGAAuditTrailList;

namespace oracle_winform.Services.Audit
{
    public interface IAuditOptionService
    {
        Task<AuditOptionListModel> GetAuditOptsWithPaginationAsync(int page = 1, int pageSize = 20, string? search = null);
        Task<AuditTrailListModel> GetAuditTrailWithPaginationAsync(int page = 1, int pageSize = 20, string? search = null, string? date = null);
        Task<FGAAuditTrailListModel> GetFGAAuditTrailWithPaginationAsync(int page = 1, int pageSize = 20, string? search = null, string? date = null);
    }
}
