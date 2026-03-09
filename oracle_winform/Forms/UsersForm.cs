using oracle_winform.ViewModels;
using oracle_winform.Models;
using oracle_winform.Types;
using oracle_winform.Services;
using Microsoft.Extensions.DependencyInjection;

namespace oracle_winform.Forms
{
    public partial class UsersForm : Form
    {
        private readonly UsersViewModel _viewModel;
        private readonly IServiceProvider _serviceProvider;
        private BindingSource _bindingSource = new BindingSource();

        public UsersForm(UsersViewModel viewModel, IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _viewModel = viewModel;
            _serviceProvider = serviceProvider;

            SetupDataBindings();
            SetupEvents();
        }

        private void SetupDataBindings()
        {
            // Bind DataGridView to Users collection
            _bindingSource.DataSource = _viewModel.Users;
            dgvUsers.DataSource = _bindingSource;

            // Hide Password column
            if (dgvUsers.Columns["Password"] != null)
            {
                dgvUsers.Columns["Password"].Visible = false;
            }

            // Bind Search TextBox
            txtSearch.DataBindings.Add("Text", _viewModel, nameof(_viewModel.SearchText), false, DataSourceUpdateMode.OnPropertyChanged);

            // Bind Page Info Label and refresh grid when data changes
            _viewModel.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(_viewModel.CurrentPage) || e.PropertyName == nameof(_viewModel.TotalPages))
                {
                    UpdatePageInfo();
                }

                if (e.PropertyName == nameof(_viewModel.Users))
                {
                    _bindingSource.ResetBindings(false);
                }
            };

            // Listen to collection changes
            _viewModel.Users.CollectionChanged += (s, e) =>
            {
                _bindingSource.ResetBindings(false);
                UpdatePageInfo();
            };
        }

        private void SetupEvents()
        {
            _viewModel.CreateUserRequested += OnCreateUserRequested;
            _viewModel.UserDetailRequested += OnUserDetailRequested;
            _viewModel.ErrorOccurred += OnErrorOccurred;
        }

        private async void UsersForm_Load(object sender, EventArgs e)
        {
            await _viewModel.LoadUsersAsync();
        }

        private async void BtnSearch_Click(object sender, EventArgs e)
        {
            await _viewModel.SearchAsync();
        }

        private async void TxtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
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

        private void BtnCreateUser_Click(object sender, EventArgs e)
        {
            _viewModel.GoToCreateUser();
        }

        private void DgvUsers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var user = _viewModel.Users[e.RowIndex];
                _viewModel.GoToUserDetail(user);
            }
        }

        private async void OnCreateUserRequested(object? sender, EventArgs e)
        {
            var metadataService = _serviceProvider.GetRequiredService<IMetadataService>();
            using var dialog = new CreateUserDialog(metadataService);

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Create the user
                    var createdUser = await _viewModel.CreateUserAsync(
                        dialog.Username,
                        dialog.Password,
                        dialog.DefaultTablespace,
                        dialog.TemporaryTablespace);

                    MessageBox.Show(
                        $"User '{createdUser.Username}' created successfully!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // Refresh list
                    await _viewModel.LoadUsersAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Failed to create user: {ex.Message}",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }
        // vào trang user detail
        private async void OnUserDetailRequested(object? sender, User user)
        {
            var viewModel = _serviceProvider.GetRequiredService<UserDetailViewModel>();
            var detailForm = new UserDetailForm(viewModel, _serviceProvider, user);

            var result = detailForm.ShowDialog();

            // Reload danh sách nếu có thay đổi (DialogResult.OK = có save hoặc drop)
            if (result == DialogResult.OK)
            {
                await _viewModel.LoadUsersAsync();
            }
        }

        private void OnErrorOccurred(object? sender, string errorMessage)
        {
            MessageBox.Show(errorMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void UpdatePageInfo()
        {
            lblPageInfo.Text = $"Page {_viewModel.CurrentPage} of {_viewModel.TotalPages} (Total: {_viewModel.TotalUsers} users)";
            btnPrevious.Enabled = _viewModel.CurrentPage > 1;
            btnNext.Enabled = _viewModel.CurrentPage < _viewModel.TotalPages;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _viewModel.CreateUserRequested -= OnCreateUserRequested;
            _viewModel.UserDetailRequested -= OnUserDetailRequested;
            _viewModel.ErrorOccurred -= OnErrorOccurred;
            base.OnFormClosing(e);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
