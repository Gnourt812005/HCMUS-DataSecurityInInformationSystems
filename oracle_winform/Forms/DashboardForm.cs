using oracle_winform.Forms.DichVu;
using oracle_winform.Forms.Patient;
using oracle_winform.Forms.PersonalInfo;
using oracle_winform.Services.PersonalInfo;

namespace oracle_winform.Forms
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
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
            MessageBox.Show("Màn hình Hồ sơ bệnh án sẽ triển khai ở bước tiếp theo.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
    }
}
