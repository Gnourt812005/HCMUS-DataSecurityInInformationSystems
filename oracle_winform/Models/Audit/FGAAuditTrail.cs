using oracle_winform.Types;

namespace oracle_winform.Models.Audit
{
    public class FGAAuditTrail
    {
        public string DbUser { get; set; } = string.Empty;
        public string PolicyName { get; set; } = string.Empty;
        public string ObjectSchema { get; set; } = string.Empty;
        public string ObjectName { get; set; } = string.Empty;
        public string StatementType { get; set; } = string.Empty;
        public string SqlText { get; set; } = string.Empty;
        public DateTime? Timestamp { get; set; }
    }

    public class FGAAuditTrailList
    {
        public List<FGAAuditTrail> Items { get; set; } = new List<FGAAuditTrail>();
        public PaginationInfo Pagination { get; set; } = new PaginationInfo();
    }
}
