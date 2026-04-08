using oracle_winform.Types;

namespace oracle_winform.Models.Notification
{
    public class NotificationList
    {
        public List<Notification> Items { get; set; } = new();
        public PaginationInfo Pagination { get; set; } = new();
    }
}
