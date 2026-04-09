using Microsoft.Extensions.DependencyInjection;
using oracle_winform.Forms.DichVu;
using oracle_winform.Forms.Patient;
using oracle_winform.Forms.PersonalInfo;
using oracle_winform.Forms.MedicalRecord;
using oracle_winform.Forms.Dialogs;
using oracle_winform.Services.Medical_history;
using oracle_winform.Services.Notification;
using oracle_winform.Services.PersonalInfo;
using oracle_winform.Services.Prescription;

namespace oracle_winform.Forms
{
    public partial class DashboardForm : Form
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly string _currentUser;
        private readonly string _roleName;

        public DashboardForm(IServiceProvider serviceProvider, string currentUser, string roleName)
        {
            _serviceProvider = serviceProvider;
            _currentUser = currentUser;
            _roleName = roleName;

            InitializeComponent();

            lblUser.Text = $"User: {_currentUser}";
            lblRole.Text = $"Role: {_roleName}";
        }

        private void Card_MouseEnter(object? sender, EventArgs e)
        {
            if (sender is Panel card)
            {
                card.BackColor = Color.FromArgb(248, 249, 250);
            }
        }

        private void Card_MouseLeave(object? sender, EventArgs e)
        {
            if (sender is Panel card)
            {
                card.BackColor = Color.White;
            }
        }

        private void CardBenhNhan_Click(object? sender, EventArgs e)
        {
            using var form = new PatientListView();
            form.ShowDialog(this);
        }

        private void CardHsba_Click(object? sender, EventArgs e)
        {
            var medicalHistoryService = _serviceProvider.GetRequiredService<IMedicalHistoryService>();
            var hsbaDvService = _serviceProvider.GetRequiredService<IHsbaDvService>();
            var prescriptionService = _serviceProvider.GetRequiredService<IPrescriptionService>();
            using var form = new MedicalRecordListView(medicalHistoryService, hsbaDvService, prescriptionService);
            form.ShowDialog(this);
        }

        private void CardDichVu_Click(object? sender, EventArgs e)
        {
            using var form = new DichVuListView();
            form.ShowDialog(this);
        }

        private void CardThongTinNhanVien_Click(object? sender, EventArgs e)
        {
            using var form = new PersonalInfoView(PersonalProfileType.Employee);
            form.ShowDialog(this);
        }

        private void CardThongTinBenhNhan_Click(object? sender, EventArgs e)
        {
            using var form = new PersonalInfoView(PersonalProfileType.Patient);
            form.ShowDialog(this);
        }

        private void BtnLogout_Click(object? sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Close();
            }
        }

        private void BtnNotification_Click(object? sender, EventArgs e)
        {
            var notificationService = _serviceProvider.GetRequiredService<INotificationService>();
            using var form = new NotificationDialog(notificationService);
            form.ShowDialog(this);
        }
    }
}
