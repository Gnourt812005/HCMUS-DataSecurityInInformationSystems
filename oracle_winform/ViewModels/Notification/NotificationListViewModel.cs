using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using oracle_winform.Services.Notification;
using NotificationModel = oracle_winform.Models.Notification.Notification;

namespace oracle_winform.ViewModels.Notification
{
    public partial class NotificationListViewModel : BaseViewModel
    {
        private readonly INotificationService _notificationService;

        [ObservableProperty]
        private ObservableCollection<NotificationModel> notifications = new();

        [ObservableProperty]
        private int currentPage = 1;

        [ObservableProperty]
        private int totalPages = 1;

        [ObservableProperty]
        private int pageSize = 20;

        [ObservableProperty]
        private int totalItems = 0;

        [ObservableProperty]
        private string searchText = string.Empty;

        [ObservableProperty]
        private string searchDate = string.Empty;

        public event EventHandler<string>? ErrorOccurred;

        public NotificationListViewModel(INotificationService notificationService)
        {
            _notificationService = notificationService;
            Title = "Danh sách thông báo";
        }

        public async Task LoadNotificationsAsync()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;

                var pageData = await _notificationService.GetThongBaoWithPaginationAsync(CurrentPage, PageSize, string.IsNullOrWhiteSpace(SearchText) ? null : SearchText, SearchDate);
                Notifications.Clear();
                foreach (var item in pageData.Items)
                {
                    Notifications.Add(item);
                }
                TotalItems = pageData.Pagination.TotalItems;
                TotalPages = pageData.Pagination.TotalPages;
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Failed to load notifications: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        public async Task NextPageAsync()
        {
            if (CurrentPage < TotalPages)
            {
                CurrentPage++;
                await LoadNotificationsAsync();
            }
        }

        public async Task PreviousPageAsync()
        {
            if (CurrentPage > 1)
            {
                CurrentPage--;
                await LoadNotificationsAsync();
            }
        }

        public async Task SearchAsync()
        {
            CurrentPage = 1;
            await LoadNotificationsAsync();
        }

        public async Task<bool> CreateNotificationAsync(
            NotificationModel notification,
            string selectedCapBac,
            IReadOnlyCollection<string> selectedKhoa,
            IReadOnlyCollection<string> selectedCoSo)
        {
            ArgumentNullException.ThrowIfNull(notification);
            ArgumentException.ThrowIfNullOrWhiteSpace(selectedCapBac);
            ArgumentNullException.ThrowIfNull(selectedKhoa);
            ArgumentNullException.ThrowIfNull(selectedCoSo);

            try
            {
                var olsLabel = BuildOlsLabel(selectedCapBac, selectedKhoa, selectedCoSo);
                await _notificationService.InsertThongBaoAsync(notification, olsLabel);
                return true;
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Failed to create notification: {ex.Message}");
                return false;
            }
        }

        private static string BuildOlsLabel(
            string selectedCapBac,
            IReadOnlyCollection<string> selectedKhoa,
            IReadOnlyCollection<string> selectedCoSo)
        {
            if (string.IsNullOrWhiteSpace(selectedCapBac))
                throw new ArgumentException("Cần chọn 1 cấp bậc.", nameof(selectedCapBac));

            var capBacCode = MapCapBac(selectedCapBac);
            var khoaCodes = selectedKhoa.Count > 0 ? string.Join(',', selectedKhoa.Select(MapKhoa).Distinct()) : string.Empty;
            var coSoCodes = selectedCoSo.Count > 0 ? string.Join(',', selectedCoSo.Select(MapCoSo).Distinct()) : string.Empty;

            var parts = new List<string> { capBacCode };
            if (!string.IsNullOrEmpty(khoaCodes)) parts.Add(khoaCodes);
            if (!string.IsNullOrEmpty(coSoCodes)) parts.Add(coSoCodes);

            return string.Join(':', parts);
        }

        private static string MapCapBac(string value)
        {
            return value.Trim() switch
            {
                "Ban Giám đốc" => "GD",
                "Lãnh đạo khoa" => "LD",
                "Nhân viên" => "NV",
                _ => throw new ArgumentException($"Cấp bậc không hợp lệ: {value}")
            };
        }

        private static string MapKhoa(string value)
        {
            return value.Trim() switch
            {
                "Khoa tiêu hóa" => "TH",
                "Khoa thần kinh" => "TK",
                "Khoa tim mạch" => "TM",
                _ => throw new ArgumentException($"Khoa không hợp lệ: {value}")
            };
        }

        private static string MapCoSo(string value)
        {
            return value.Trim() switch
            {
                "Hồ Chí Minh" => "HCM",
                "Hải Phòng" => "HP",
                "Hà Nội" => "HN",
                _ => throw new ArgumentException($"Cơ sở không hợp lệ: {value}")
            };
        }
    }
}