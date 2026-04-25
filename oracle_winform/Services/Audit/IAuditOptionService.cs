using AuditOptionListModel = oracle_winform.Models.Audit.AuditOptionList;

namespace oracle_winform.Services.Audit
{
    public interface IAuditOptionService
    {
        Task<AuditOptionListModel> GetAuditOptsWithPaginationAsync(int page = 1, int pageSize = 20, string? search = null);
    }
}
