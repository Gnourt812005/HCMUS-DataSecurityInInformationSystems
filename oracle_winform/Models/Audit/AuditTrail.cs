using oracle_winform.Types;

namespace oracle_winform.Models.Audit
{
    public class AuditTrail
    {
        public int SessionId { get; set; }
        public string Username { get; set; } = string.Empty;
        public DateTime? Timestamp { get; set; }
        public string Owner { get; set; } = string.Empty;
        public string ObjName { get; set; } = string.Empty;
        public string ActionName { get; set; } = string.Empty;
    }

    public class AuditTrailList
    {
        public List<AuditTrail> Items { get; set; } = new List<AuditTrail>();
        public PaginationInfo Pagination { get; set; } = new PaginationInfo();
    }
}
