using oracle_winform.Types;

namespace oracle_winform.Models.Audit
{
    public class AuditOptionList
    {
        public List<AuditOption> Items { get; set; } = new();
        public PaginationInfo Pagination { get; set; } = new();
    }
}
