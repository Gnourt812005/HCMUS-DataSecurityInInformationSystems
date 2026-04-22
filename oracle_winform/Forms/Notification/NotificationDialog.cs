using oracle_winform.Services.Notification;
using oracle_winform.ViewModels.Notification;

namespace oracle_winform.Forms.Dialogs
{
    public partial class NotificationDialog : Form
    {
        private readonly BindingSource _bindingSource = new();
        private readonly INotificationService _notificationService;
        private readonly NotificationListViewModel _viewModel;

        public NotificationDialog(INotificationService notificationService)
        {
            InitializeComponent();

            ArgumentNullException.ThrowIfNull(notificationService);

            _notificationService = notificationService;
            _viewModel = new NotificationListViewModel(notificationService);
            _viewModel.ErrorOccurred += OnErrorOccurred;

            _bindingSource.DataSource = _viewModel.Notifications;
            dgvNotifications.DataSource = _bindingSource;

            Shown += NotificationDialog_Shown;

            btnSearch.Click += BtnSearch_Click;
            btnNextPage.Click += BtnNextPage_Click;
            btnPreviousPage.Click += BtnPreviousPage_Click;
            btnCreateNotification.Click += BtnCreateNotification_Click;
            btnClose.Click += BtnClose_Click;
            chkSearchByDate.CheckedChanged += ChkSearchByDate_CheckedChanged;
        }

        private async void NotificationDialog_Shown(object? sender, EventArgs e)
        {
            await _viewModel.LoadNotificationsAsync();
            _bindingSource.ResetBindings(false);
            UpdatePaginationLabel();
        }

        private void UpdatePaginationLabel()
        {
            lblPageInfo.Text = $"Trang {_viewModel.CurrentPage} / {_viewModel.TotalPages}";
            btnPreviousPage.Enabled = _viewModel.CurrentPage > 1;
            btnNextPage.Enabled = _viewModel.CurrentPage < _viewModel.TotalPages;
        }

        private async void BtnNextPage_Click(object? sender, EventArgs e)
        {
            await _viewModel.NextPageAsync();
            _bindingSource.ResetBindings(false);
            UpdatePaginationLabel();
        }

        private async void BtnPreviousPage_Click(object? sender, EventArgs e)
        {
            await _viewModel.PreviousPageAsync();
            _bindingSource.ResetBindings(false);
            UpdatePaginationLabel();
        }

        private async void BtnSearch_Click(object? sender, EventArgs e)
        {
            _viewModel.SearchText = txtSearch.Text;
            _viewModel.SearchDate = chkSearchByDate.Checked ? dtpSearchDate.Value.ToString("yyyy-MM-dd") : null;
            await _viewModel.SearchAsync();
            _bindingSource.ResetBindings(false);
            UpdatePaginationLabel();
        }

        private async void BtnCreateNotification_Click(object? sender, EventArgs e)
        {
            using var createDialog = new CreateNotificationDialog(_notificationService);
            if (createDialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            await _viewModel.LoadNotificationsAsync();
            _bindingSource.ResetBindings(false);
            UpdatePaginationLabel();

            MessageBox.Show("Tạo thông báo thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnClose_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void ChkSearchByDate_CheckedChanged(object? sender, EventArgs e)
        {
            dtpSearchDate.Enabled = chkSearchByDate.Checked;
        }

        private void OnErrorOccurred(object? sender, string errorMessage)
        {
            MessageBox.Show(errorMessage, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _viewModel.ErrorOccurred -= OnErrorOccurred;
            base.OnFormClosing(e);
        }
    }
}