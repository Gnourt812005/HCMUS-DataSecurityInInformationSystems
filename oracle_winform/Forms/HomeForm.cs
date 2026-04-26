using Microsoft.Extensions.DependencyInjection;
using oracle_winform.Forms.HospitalUser;
using oracle_winform.ViewModels;
using oracle_winform.Services.Audit;
using oracle_winform.Forms.Audit;

namespace oracle_winform.Forms
{
    public partial class HomeForm : Form
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly string _currentUser;

        public HomeForm(IServiceProvider serviceProvider, string currentUser)
        {
            _serviceProvider = serviceProvider;
            _currentUser = currentUser;
            
            InitializeComponent();
            
            // Set user label sau khi Designer tạo controls
            lblUser.Text = $"User: {_currentUser}";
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

        private void CardRoles_Click(object? sender, EventArgs e)
        {
            try
            {
                var viewModel = _serviceProvider.GetRequiredService<RolesViewModel>();
                var rolesForm = new RolesForm(viewModel, _serviceProvider);
                
                rolesForm.Owner = this;

                rolesForm.FormClosed += (s, args) =>
                {
                    this.Show();
                    this.Activate();
                };

                rolesForm.Shown += (s, args) =>
                {
                    this.Hide();
                };

                rolesForm.Show();
            }
            catch (Exception ex)
            {
                this.Show();
                MessageBox.Show($"Error: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CardUsers_Click(object? sender, EventArgs e)
        {
            try
            {
                //var viewModel = _serviceProvider.GetRequiredService<UsersViewModel>();
                var usersForm = _serviceProvider.GetRequiredService<UsersForm>();


                usersForm.Owner = this;

                usersForm.FormClosed += (s, args) =>
                {
                    this.Show();
                    this.Activate();
                };

                usersForm.Shown += (s, args) =>
                {
                    this.Hide();
                };

                usersForm.Show();
            }
            catch (Exception ex)
            {
                this.Show();
                MessageBox.Show($"Error: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CardHospitalUser_Click(object? sender, EventArgs e)
        {
            try
            {
                var hospitalUserForm = _serviceProvider.GetRequiredService<HospitalUserForm>();

                hospitalUserForm.Owner = this;

                hospitalUserForm.FormClosed += (s, args) =>
                {
                    this.Show();
                    this.Activate();
                };

                hospitalUserForm.Shown += (s, args) =>
                {
                    this.Hide();
                };

                hospitalUserForm.Show();
            }
            catch (Exception ex)
            {
                this.Show();
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CardAudit_Click(object? sender, EventArgs e)
        {
            try
            {
                var auditService = _serviceProvider.GetRequiredService<IAuditOptionService>();
                var auditView = new AuditView(auditService);
                auditView.Owner = this;

                auditView.FormClosed += (s, args) =>
                {
                    this.Show();
                    this.Activate();
                };

                auditView.Shown += (s, args) =>
                {
                    this.Hide();
                };

                auditView.Show();
            }
            catch (Exception ex)
            {
                this.Show();
                MessageBox.Show($"Error: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
