using oracle_winform.Services.Notification;
using oracle_winform.ViewModels.Notification;
using NotificationModel = oracle_winform.Models.Notification.Notification;

namespace oracle_winform.Forms.Dialogs
{
    public partial class CreateNotificationDialog : Form
    {
        private readonly NotificationListViewModel _viewModel;

        public string NoiDung => txtNoiDung.Text.Trim();
        public DateTime NgayGio => dtpNgayGio.Value;
        public string DiaDiem => txtDiaDiem.Text.Trim();
        public List<string> SelectedKhoa => GetCheckedItems(clbKhoa);
        public List<string> SelectedCoSo => GetCheckedItems(clbCoSo);
        public List<string> SelectedCapBac => GetCheckedItems(clbCapBac);

        public CreateNotificationDialog(INotificationService notificationService)
        {
            ArgumentNullException.ThrowIfNull(notificationService);

            InitializeComponent();
            _viewModel = new NotificationListViewModel(notificationService);
            _viewModel.ErrorOccurred += ViewModel_ErrorOccurred;
            dtpNgayGio.Value = DateTime.Now;
            AcceptButton = btnConfirm;
            CancelButton = btnCancel;
        }

        private async void BtnConfirm_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NoiDung))
            {
                MessageBox.Show("Vui lòng nhập nội dung thông báo.", "Thiếu dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNoiDung.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(DiaDiem))
            {
                MessageBox.Show("Vui lòng nhập địa điểm.", "Thiếu dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiaDiem.Focus();
                return;
            }

            if (SelectedKhoa.Count == 0 || SelectedCoSo.Count == 0 || SelectedCapBac.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất 1 mục ở mỗi danh sách Khoa, Cơ sở và Cấp bậc.", "Thiếu dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var notification = new NotificationModel
            {
                NoiDung = NoiDung,
                NgayGio = NgayGio,
                DiaDiem = DiaDiem
            };

            var created = await _viewModel.CreateNotificationAsync(notification, SelectedCapBac, SelectedKhoa, SelectedCoSo);
            if (created)
            {
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void ViewModel_ErrorOccurred(object? sender, string errorMessage)
        {
            MessageBox.Show(errorMessage, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _viewModel.ErrorOccurred -= ViewModel_ErrorOccurred;
            base.OnFormClosing(e);
        }

        private static List<string> GetCheckedItems(CheckedListBox checkedListBox)
        {
            return checkedListBox.CheckedItems.Cast<object>()
                .Select(item => item.ToString() ?? string.Empty)
                .Where(item => !string.IsNullOrWhiteSpace(item))
                .ToList();
        }
    }
}
