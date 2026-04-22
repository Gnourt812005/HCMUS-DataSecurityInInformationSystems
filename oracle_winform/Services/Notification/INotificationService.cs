using oracle_winform.Models.Notification;
using NotificationListModel = oracle_winform.Models.Notification.NotificationList;
using NotificationModel = oracle_winform.Models.Notification.Notification;

namespace oracle_winform.Services.Notification
{
    public interface INotificationService
    {
        Task<NotificationListModel> GetThongBaoWithPaginationAsync(int page = 1, int pageSize = 20, string? search = null, string? date = null);
        Task InsertThongBaoAsync(NotificationModel thongBao, string olsLabel);
        Task UpdateThongBaoAsync(NotificationModel thongBao);
        Task DeleteThongBaoAsync(int maTB);
    }
}