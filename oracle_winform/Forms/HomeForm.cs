using Microsoft.Extensions.DependencyInjection;
using oracle_winform.ViewModels;

namespace oracle_winform.Forms
{
    public partial class HomeForm : Form
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly string _currentUser;

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblUser;
        private Button btnLogout;
        
        private Panel pnlDashboard;
        private Panel cardRoles;
        private Panel cardUsers;

        public HomeForm(IServiceProvider serviceProvider, string currentUser)
        {
            _serviceProvider = serviceProvider;
            _currentUser = currentUser;
            
            InitializeComponent();
            InitializeCards();
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new Panel();
            this.lblTitle = new Label();
            this.lblUser = new Label();
            this.btnLogout = new Button();
            this.pnlDashboard = new Panel();
            this.cardRoles = new Panel();
            this.cardUsers = new Panel();

            this.SuspendLayout();

            // 
            // Form
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Oracle Access Control Manager";
            this.BackColor = Color.FromArgb(240, 242, 245);

            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = Color.FromArgb(13, 110, 253);
            this.pnlHeader.Dock = DockStyle.Top;
            this.pnlHeader.Height = 80;
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblUser);
            this.pnlHeader.Controls.Add(this.btnLogout);

            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = false;
            this.lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.White;
            this.lblTitle.Location = new Point(30, 20);
            this.lblTitle.Size = new Size(500, 40);
            this.lblTitle.Text = " Oracle Access Control Manager";
            this.lblTitle.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // lblUser
            // 
            this.lblUser.AutoSize = false;
            this.lblUser.Font = new Font("Segoe UI", 11F);
            this.lblUser.ForeColor = Color.White;
            this.lblUser.Location = new Point(600, 25);
            this.lblUser.Size = new Size(180, 30);
            this.lblUser.Text = $" User: {_currentUser}";
            this.lblUser.TextAlign = ContentAlignment.MiddleRight;

            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = Color.FromArgb(220, 53, 69);
            this.btnLogout.FlatStyle = FlatStyle.Flat;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnLogout.ForeColor = Color.White;
            this.btnLogout.Location = new Point(790, 23);
            this.btnLogout.Size = new Size(90, 34);
            this.btnLogout.Text = "Logout";
            this.btnLogout.Cursor = Cursors.Hand;
            this.btnLogout.Click += BtnLogout_Click;

            // 
            // pnlDashboard
            // 
            this.pnlDashboard.Dock = DockStyle.Fill;
            this.pnlDashboard.Padding = new Padding(50);
            this.pnlDashboard.Controls.Add(this.cardRoles);
            this.pnlDashboard.Controls.Add(this.cardUsers);

            // Add controls to form
            this.Controls.Add(this.pnlDashboard);
            this.Controls.Add(this.pnlHeader);

            this.ResumeLayout(false);
        }

        private void InitializeCards()
        {
            // 
            // cardRoles
            // 
            this.cardRoles.BackColor = Color.White;
            this.cardRoles.Location = new Point(100, 150);
            this.cardRoles.Size = new Size(280, 280);
            this.cardRoles.Cursor = Cursors.Hand;
            this.cardRoles.BorderStyle = BorderStyle.FixedSingle;
            this.cardRoles.Click += CardRoles_Click;
            this.cardRoles.MouseEnter += Card_MouseEnter;
            this.cardRoles.MouseLeave += Card_MouseLeave;

            var lblRolesIcon = new Label
            {
                AutoSize = false,
                Font = new Font("Segoe UI", 48F),
                Location = new Point(80, 40),
                Size = new Size(120, 80),
                Text = "",
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblRolesTitle = new Label
            {
                AutoSize = false,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 37, 41),
                Location = new Point(20, 130),
                Size = new Size(240, 40),
                Text = "ROLES",
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblRolesDesc = new Label
            {
                AutoSize = false,
                Font = new Font("Segoe UI", 11F),
                ForeColor = Color.FromArgb(108, 117, 125),
                Location = new Point(20, 170),
                Size = new Size(240, 80),
                Text = "Manage database roles\nGrant & revoke privileges\nAssign users to roles",
                TextAlign = ContentAlignment.TopCenter
            };

            this.cardRoles.Controls.Add(lblRolesIcon);
            this.cardRoles.Controls.Add(lblRolesTitle);
            this.cardRoles.Controls.Add(lblRolesDesc);

            // Make all controls clickable
            lblRolesIcon.Click += CardRoles_Click;
            lblRolesTitle.Click += CardRoles_Click;
            lblRolesDesc.Click += CardRoles_Click;
            lblRolesIcon.Cursor = Cursors.Hand;
            lblRolesTitle.Cursor = Cursors.Hand;
            lblRolesDesc.Cursor = Cursors.Hand;

            // 
            // cardUsers
            // 
            this.cardUsers.BackColor = Color.White;
            this.cardUsers.Location = new Point(520, 150);
            this.cardUsers.Size = new Size(280, 280);
            this.cardUsers.Cursor = Cursors.Hand;
            this.cardUsers.BorderStyle = BorderStyle.FixedSingle;
            this.cardUsers.Click += CardUsers_Click;
            this.cardUsers.MouseEnter += Card_MouseEnter;
            this.cardUsers.MouseLeave += Card_MouseLeave;

            var lblUsersIcon = new Label
            {
                AutoSize = false,
                Font = new Font("Segoe UI", 48F),
                Location = new Point(80, 40),
                Size = new Size(120, 80),
                Text = "",
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblUsersTitle = new Label
            {
                AutoSize = false,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 37, 41),
                Location = new Point(20, 130),
                Size = new Size(240, 40),
                Text = "USERS",
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblUsersDesc = new Label
            {
                AutoSize = false,
                Font = new Font("Segoe UI", 11F),
                ForeColor = Color.FromArgb(108, 117, 125),
                Location = new Point(20, 170),
                Size = new Size(240, 80),
                Text = "Manage database users\nCreate & edit users\nAssign roles & privileges",
                TextAlign = ContentAlignment.TopCenter
            };

            this.cardUsers.Controls.Add(lblUsersIcon);
            this.cardUsers.Controls.Add(lblUsersTitle);
            this.cardUsers.Controls.Add(lblUsersDesc);

            // Make all controls clickable
            lblUsersIcon.Click += CardUsers_Click;
            lblUsersTitle.Click += CardUsers_Click;
            lblUsersDesc.Click += CardUsers_Click;
            lblUsersIcon.Cursor = Cursors.Hand;
            lblUsersTitle.Cursor = Cursors.Hand;
            lblUsersDesc.Cursor = Cursors.Hand;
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
            var viewModel = _serviceProvider.GetRequiredService<RolesViewModel>();
            var rolesForm = new RolesForm(viewModel, _serviceProvider);
            rolesForm.ShowDialog();
        }

        private void CardUsers_Click(object? sender, EventArgs e)
        {
            var viewModel = _serviceProvider.GetRequiredService<UsersViewModel>();
            var usersForm = new UsersForm(viewModel, _serviceProvider);
            usersForm.ShowDialog();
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
