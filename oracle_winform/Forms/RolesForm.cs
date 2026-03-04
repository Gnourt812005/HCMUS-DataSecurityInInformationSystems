using oracle_winform.ViewModels;
using oracle_winform.Models;
using oracle_winform.Types;
using Microsoft.Extensions.DependencyInjection;

namespace oracle_winform.Forms
{
    public partial class RolesForm : Form
    {
        private readonly RolesViewModel _viewModel;
        private readonly IServiceProvider _serviceProvider;
        private BindingSource _bindingSource = new BindingSource();

        public RolesForm(RolesViewModel viewModel, IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _viewModel = viewModel;
            _serviceProvider = serviceProvider;

            SetupDataBindings();
            SetupEvents();
        }

        private void SetupDataBindings()
        {
            // Bind DataGridView to Roles collection
            _bindingSource.DataSource = _viewModel.Roles;
            dgvRoles.DataSource = _bindingSource;

            // Listen to pagination changes to update UI
            _viewModel.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(_viewModel.CurrentPage) ||
                    e.PropertyName == nameof(_viewModel.TotalPages) ||
                    e.PropertyName == nameof(_viewModel.TotalRoles))
                {
                    UpdatePageInfo();
                }
            };

            // Listen to collection changes - đủ để update DataGridView
            _viewModel.Roles.CollectionChanged += (s, e) =>
            {
                _bindingSource.ResetBindings(false);
                UpdatePageInfo();
            };
        }

        private void SetupEvents()
        {
            _viewModel.CreateRoleRequested += OnCreateRoleRequested;
            _viewModel.RoleDetailRequested += OnRoleDetailRequested;
            _viewModel.ErrorOccurred += OnErrorOccurred;
        }

        private async void RolesForm_Load(object sender, EventArgs e)
        {
            await _viewModel.LoadRolesAsync();
        }

        private async void TxtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                // Đọc giá trị trực tiếp và set vào ViewModel
                _viewModel.SearchText = txtSearch.Text;
                await _viewModel.SearchAsync();
            }
        }

        private async void BtnPrevious_Click(object sender, EventArgs e)
        {
            await _viewModel.PreviousPageAsync();
        }

        private async void BtnNext_Click(object sender, EventArgs e)
        {
            await _viewModel.NextPageAsync();
        }

        private void BtnCreateRole_Click(object sender, EventArgs e)
        {
            _viewModel.GoToCreateRole();
        }

        private void BtnBack_Click(object? sender, EventArgs e)
        {
            this.Close();  // Đóng form → trigger FormClosed → HomeForm.Show()
        }

        private void DgvRoles_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var role = _viewModel.Roles[e.RowIndex];
                _viewModel.GoToRoleDetail(role);
            }
        }

        private async void OnCreateRoleRequested(object? sender, EventArgs e)
        {
            using var dialog = new CreateRoleDialog();

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var createdRole = await _viewModel.CreateRoleAsync(dialog.RoleName, dialog.Password);

                    MessageBox.Show(
                        $"Role '{createdRole.Name}' created successfully!\n\nYou can now grant privileges in the Role Detail page.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    await _viewModel.LoadRolesAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Failed to create role: {ex.Message}",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void OnRoleDetailRequested(object? sender, Role role)
        {
            try
            {
                var viewModel = _serviceProvider.GetRequiredService<RoleDetailViewModel>();
                var detailForm = new RoleDetailForm(viewModel, _serviceProvider, role);

                detailForm.Owner = this;

                detailForm.FormClosed += (s, args) =>
                {
                    this.Show();
                    this.Activate();

                    _ = _viewModel.LoadRolesAsync();
                };

                detailForm.Shown += (s, args) =>
                {
                    this.Hide();
                };

                detailForm.Show();
            }
            catch (Exception ex)
            {
                this.Show();
                OnErrorOccurred(this, $"Failed to open role detail: {ex.Message}");
            }
        }

        private void OnErrorOccurred(object? sender, string errorMessage)
        {
            MessageBox.Show(errorMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void UpdatePageInfo()
        {
            lblPageInfo.Text = $"Page {_viewModel.CurrentPage} of {_viewModel.TotalPages} (Total: {_viewModel.TotalRoles} roles)";
            btnPrevious.Enabled = _viewModel.CurrentPage > 1;
            btnNext.Enabled = _viewModel.CurrentPage < _viewModel.TotalPages;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _viewModel.CreateRoleRequested -= OnCreateRoleRequested;
            _viewModel.RoleDetailRequested -= OnRoleDetailRequested;
            _viewModel.ErrorOccurred -= OnErrorOccurred;
            base.OnFormClosing(e);
        }
    }
}
