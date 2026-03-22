using oracle_winform.ViewModels;
using oracle_winform.Models;

namespace oracle_winform.Forms
{
    public partial class RoleSelectionDialog : Form
    {
        private readonly RoleSelectionViewModel _viewModel;
        private BindingSource _bindingSource = new BindingSource();

        public UserRole? SelectedRole => _viewModel.SelectedRole;

        public RoleSelectionDialog(RoleSelectionViewModel viewModel)
        {
            _viewModel = viewModel;
            InitializeComponent();
            SetupDataBindings();
            SetupEvents();
            LoadData();
        }

        private void SetupDataBindings()
        {
            // Bind title
            lblTitle.DataBindings.Add("Text", _viewModel, nameof(_viewModel.Title));

            // Bind DataGridView
            _bindingSource.DataSource = _viewModel.Roles;
            dgvRoles.DataSource = _bindingSource;

            // Bind search
            txtSearch.DataBindings.Add("Text", _viewModel, nameof(_viewModel.SearchText), false, DataSourceUpdateMode.OnPropertyChanged);

            // Listen to property changes
            _viewModel.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(_viewModel.CurrentPage) || e.PropertyName == nameof(_viewModel.TotalPages))
                {
                    UpdatePageInfo();
                }
            };

            // Listen to collection changes
            _viewModel.Roles.CollectionChanged += (s, e) =>
            {
                _bindingSource.ResetBindings(false);
                UpdatePageInfo();
                UpdateNoRolesLabel();
            };
        }

        private void SetupEvents()
        {
            _viewModel.ErrorOccurred += OnErrorOccurred;
        }

        private async void LoadData()
        {
            await _viewModel.LoadRolesAsync();
        }

        private void UpdatePageInfo()
        {
            lblPageInfo.Text = $"Page {_viewModel.CurrentPage} / {_viewModel.TotalPages}";
            btnPrevious.Enabled = _viewModel.CurrentPage > 1;
            btnNext.Enabled = _viewModel.CurrentPage < _viewModel.TotalPages;
        }

        private void UpdateNoRolesLabel()
        {
            bool hasNoRoles = _viewModel.Roles.Count == 0;
            lblNoRoles.Visible = hasNoRoles;
            dgvRoles.Visible = !hasNoRoles;
            // Always enable OK - user can proceed to homepage even without roles
            btnOK.Enabled = true;
        }

        private async void BtnSearch_Click(object? sender, EventArgs e)
        {
            await _viewModel.SearchAsync();
        }

        private async void TxtSearch_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await _viewModel.SearchAsync();
            }
        }

        private async void BtnPrevious_Click(object? sender, EventArgs e)
        {
            await _viewModel.PreviousPageAsync();
        }

        private async void BtnNext_Click(object? sender, EventArgs e)
        {
            await _viewModel.NextPageAsync();
        }

        private void DgvRoles_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvRoles.SelectedRows.Count > 0)
            {
                var index = dgvRoles.SelectedRows[0].Index;
                _viewModel.SelectedRole = _viewModel.Roles[index];
            }
        }

        private async void DgvRoles_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                await ConfirmSelection();
            }
        }

        private async void BtnOK_Click(object? sender, EventArgs e)
        {
            await ConfirmSelection();
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            // User wants to go back to login page
            this.DialogResult = DialogResult.Abort;
            this.Close();
        }

        private async Task ConfirmSelection()
        {
            // If no role selected (user has no roles), just proceed to homepage
            if (_viewModel.SelectedRole == null)
            {
                if (_viewModel.Roles.Count == 0)
                {
                    // User has no roles - allow them to proceed with default privileges
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                    return;
                }
                else
                {
                    // User has roles but didn't select one
                    MessageBox.Show("Please select a role.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            // Get password from textbox (if provided)
            string? password = string.IsNullOrWhiteSpace(txtPassword.Text) ? null : txtPassword.Text;

            bool success = await _viewModel.SetSelectedRoleAsync(password);
            if (success)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void OnErrorOccurred(object? sender, string errorMessage)
        {
            MessageBox.Show(errorMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
