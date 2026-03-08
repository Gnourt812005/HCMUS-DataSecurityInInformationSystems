using oracle_winform.Models;
using oracle_winform.ViewModels;
using oracle_winform.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;

namespace oracle_winform.Forms
{
    public partial class UserDetailForm : Form
    {
        private readonly UserDetailViewModel _viewModel;
        private readonly IServiceProvider _serviceProvider;
        private readonly IMetadataService _metadataService;
        private bool _isDirty = false;

        public UserDetailForm(UserDetailViewModel viewModel, IServiceProvider serviceProvider, User user)
        {
            InitializeComponent();
            _viewModel = viewModel;
            _serviceProvider = serviceProvider;
            _metadataService = serviceProvider.GetRequiredService<IMetadataService>();

            // Set User vào ViewModel
            _viewModel.User = user;

            LoadTablespacesAsync();
            SetupDataBindings();
            SetupEvents();
        }

        private async void LoadTablespacesAsync()
        {
            try
            {
                // Load default tablespaces
                var defaultTablespaces = await _metadataService.GetDefaultTablespacesAsync();
                cboDefaultTablespace.Items.Clear();
                foreach (var ts in defaultTablespaces)
                {
                    cboDefaultTablespace.Items.Add(ts);
                }

                // Load temporary tablespaces
                var tempTablespaces = await _metadataService.GetTemporaryTablespacesAsync();
                cboTempTablespace.Items.Clear();
                foreach (var ts in tempTablespaces)
                {
                    cboTempTablespace.Items.Add(ts);
                }

                // Set current values from ViewModel
                if (!string.IsNullOrEmpty(_viewModel.DefaultTablespace) && 
                    cboDefaultTablespace.Items.Contains(_viewModel.DefaultTablespace))
                {
                    cboDefaultTablespace.SelectedItem = _viewModel.DefaultTablespace;
                }

                if (!string.IsNullOrEmpty(_viewModel.TempTablespace) && 
                    cboTempTablespace.Items.Contains(_viewModel.TempTablespace))
                {
                    cboTempTablespace.SelectedItem = _viewModel.TempTablespace;
                }

                System.Diagnostics.Debug.WriteLine($"[UserDetailForm] Loaded {defaultTablespaces.Count} default, {tempTablespaces.Count} temporary tablespaces");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load tablespaces: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupDataBindings()
        {
            // ✅ Bind Title - Dùng PropertyChanged event thay vì lambda
            _viewModel.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(_viewModel.Username) || 
                    e.PropertyName == nameof(_viewModel.FormTitle))
                {
                    lblTitle.Text = _viewModel.FormTitle;
                }
            };
            lblTitle.Text = _viewModel.FormTitle; // Initial set

            // Bind Created Date
            lblCreatedValue.DataBindings.Add("Text", _viewModel, nameof(_viewModel.CreatedFormatted));

            // Bind Username (read-only)
            txtUsername.DataBindings.Add("Text", _viewModel, nameof(_viewModel.Username));

            // Bind ComboBoxes - Use SelectedItem binding
            var defaultTsBinding = new Binding("SelectedItem", _viewModel, nameof(_viewModel.DefaultTablespace), true, DataSourceUpdateMode.OnPropertyChanged);
            cboDefaultTablespace.DataBindings.Add(defaultTsBinding);

            var tempTsBinding = new Binding("SelectedItem", _viewModel, nameof(_viewModel.TempTablespace), true, DataSourceUpdateMode.OnPropertyChanged);
            cboTempTablespace.DataBindings.Add(tempTsBinding);

            // Password và ConfirmPassword KHÔNG bind (user nhập manual)
        }

        private void SetupEvents()
        {
            // Track text changes for dirty flag
            txtPassword.TextChanged += (s, e) => _isDirty = true;
            txtConfirmPassword.TextChanged += (s, e) => _isDirty = true;
            cboDefaultTablespace.SelectedIndexChanged += (s, e) => _isDirty = true;
            cboTempTablespace.SelectedIndexChanged += (s, e) => _isDirty = true;

            // Subscribe to ViewModel events
            _viewModel.ErrorOccurred += OnErrorOccurred;
            _viewModel.SuccessNotification += OnSuccessNotification;
        }

        private void OnErrorOccurred(object? sender, string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void OnSuccessNotification(object? sender, string message)
        {
            MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void BtnSave_Click(object? sender, EventArgs e)
        {
            btnSave.Enabled = false;
            btnSave.Text = "Saving...";

            try
            {
                // Get password từ textbox (không bind trực tiếp)
                _viewModel.Password = txtPassword.Text;
                _viewModel.ConfirmPassword = txtConfirmPassword.Text;

                await _viewModel.SaveChangesAsync();

                _isDirty = false;

                // Clear password fields sau khi save
                txtPassword.Clear();
                txtConfirmPassword.Clear();
            }
            catch (Exception ex)
            {
                // Error đã được handle qua event, chỉ log thêm nếu cần
                System.Diagnostics.Debug.WriteLine($"[UserDetailForm] Save error: {ex.Message}");
            }
            finally
            {
                btnSave.Enabled = true;
                btnSave.Text = "Save Changes";
            }
        }

        private async void BtnDrop_Click(object? sender, EventArgs e)
        {
            var result = MessageBox.Show(
                $"Are you sure you want to drop user '{_viewModel.Username}'?\n\nThis action cannot be undone!",
                "Confirm Drop User",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    await _viewModel.DropUserAsync();

                    _isDirty = false;
                    this.DialogResult = DialogResult.OK; // Signal success to parent
                    this.Close();
                }
                catch (Exception ex)
                {
                    // Error đã được handle qua event
                    System.Diagnostics.Debug.WriteLine($"[UserDetailForm] Drop error: {ex.Message}");
                }
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_isDirty && e.CloseReason == CloseReason.UserClosing)
            {
                var result = MessageBox.Show(
                    "You have unsaved changes. Do you want to close without saving?",
                    "Unsaved Changes",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result != DialogResult.Yes)
                {
                    e.Cancel = true;
                    return;
                }
            }

            // Cleanup
            _viewModel.ErrorOccurred -= OnErrorOccurred;
            _viewModel.SuccessNotification -= OnSuccessNotification;

            base.OnFormClosing(e);
        }
    }
}
