using oracle_winform.ViewModels.MedicalRecord;
using System;
using System.Windows.Forms;

namespace oracle_winform.Forms.MedicalRecord
{
    public partial class AllocateDoctorView : Form
    {
        private readonly MedicalRecordListViewModel _viewModel;

        public AllocateDoctorView(int? maHsba, MedicalRecordListViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;

            if (maHsba.HasValue)
            {
                txtMaHsba.Text = maHsba.Value.ToString();
                txtMaHsba.ReadOnly = true;
            }
            else
            {
                txtMaHsba.ReadOnly = false;
            }

            btnUpdate.Click += BtnUpdate_Click;
            btnCancel.Click += BtnCancel_Click;
        }

        private async void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaHsba.Text) || string.IsNullOrWhiteSpace(txtMaBs.Text) || string.IsNullOrWhiteSpace(txtMaKhoa.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã HSBA, Mã bác sĩ và Mã khoa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtMaHsba.Text, out int maHsba))
            {
                MessageBox.Show("Mã HSBA phải là số nguyên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtMaBs.Text, out int maBs))
            {
                MessageBox.Show("Mã bác sĩ phải là số nguyên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var result = await _viewModel.AllocateDoctorAsync(maHsba, maBs, txtMaKhoa.Text);
                if (result)
                {
                    MessageBox.Show("Cập nhật thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi không xác định: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}