using oracle_winform.Services.PersonalInfo;
using oracle_winform.ViewModels.PersonalInfo;
using Microsoft.Extensions.DependencyInjection;

namespace oracle_winform.Forms.PersonalInfo
{
    public partial class PersonalInfoView : Form
    {
        private readonly PersonalInfoViewModel _viewModel;

        public PersonalInfoView(PersonalProfileType profileType, string currentUser)
        {
            InitializeComponent();

            var personalInfoService = Program.ServiceProvider!.GetRequiredService<IPersonalInfoService>();
            _viewModel = new PersonalInfoViewModel(personalInfoService, profileType, currentUser);
            _viewModel.ErrorOccurred += OnErrorOccurred;
            _viewModel.SuccessOccurred += OnSuccessOccurred;

            BindData();
            Shown += PersonalInfoView_Shown;
        }

        private async void PersonalInfoView_Shown(object? sender, EventArgs e)
        {
            await _viewModel.LoadAsync();
            ApplyProfileMode();
            ApplyEditMode(_viewModel.IsEditMode);
        }

        private void BindData()
        {
            // Employee bindings
            txtMaNv.DataBindings.Add("Text", _viewModel, nameof(_viewModel.MaNv));
            txtHoTen.DataBindings.Add("Text", _viewModel, nameof(_viewModel.HoTen), false, DataSourceUpdateMode.OnPropertyChanged);
            txtEmpPhai.DataBindings.Add("Text", _viewModel, nameof(_viewModel.Phai), false, DataSourceUpdateMode.OnPropertyChanged);
            dtpEmpNgaySinh.DataBindings.Add("Value", _viewModel, nameof(_viewModel.NgaySinh), false, DataSourceUpdateMode.OnPropertyChanged);
            txtEmpCccd.DataBindings.Add("Text", _viewModel, nameof(_viewModel.Cccd), false, DataSourceUpdateMode.OnPropertyChanged);
            txtVaiTro.DataBindings.Add("Text", _viewModel, nameof(_viewModel.VaiTro), false, DataSourceUpdateMode.OnPropertyChanged);
            txtChuyenKhoa.DataBindings.Add("Text", _viewModel, nameof(_viewModel.ChuyenKhoa), false, DataSourceUpdateMode.OnPropertyChanged);
            txtSoDt.DataBindings.Add("Text", _viewModel, nameof(_viewModel.SoDt), false, DataSourceUpdateMode.OnPropertyChanged);
            txtQueQuan.DataBindings.Add("Text", _viewModel, nameof(_viewModel.QueQuan), false, DataSourceUpdateMode.OnPropertyChanged);

            // Patient bindings
            txtMaBn.DataBindings.Add("Text", _viewModel, nameof(_viewModel.MaBn));
            txtTenBn.DataBindings.Add("Text", _viewModel, nameof(_viewModel.TenBn), false, DataSourceUpdateMode.OnPropertyChanged);
            txtPhai.DataBindings.Add("Text", _viewModel, nameof(_viewModel.Phai), false, DataSourceUpdateMode.OnPropertyChanged);
            dtpNgaySinh.DataBindings.Add("Value", _viewModel, nameof(_viewModel.NgaySinh), false, DataSourceUpdateMode.OnPropertyChanged);
            txtCccd.DataBindings.Add("Text", _viewModel, nameof(_viewModel.Cccd), false, DataSourceUpdateMode.OnPropertyChanged);
            txtSoNha.DataBindings.Add("Text", _viewModel, nameof(_viewModel.SoNha), false, DataSourceUpdateMode.OnPropertyChanged);
            txtTenDuong.DataBindings.Add("Text", _viewModel, nameof(_viewModel.TenDuong), false, DataSourceUpdateMode.OnPropertyChanged);
            txtQuanHuyen.DataBindings.Add("Text", _viewModel, nameof(_viewModel.QuanHuyen), false, DataSourceUpdateMode.OnPropertyChanged);
            txtTinhTp.DataBindings.Add("Text", _viewModel, nameof(_viewModel.TinhTp), false, DataSourceUpdateMode.OnPropertyChanged);
            txtTienSuBenh.DataBindings.Add("Text", _viewModel, nameof(_viewModel.TienSuBenh), false, DataSourceUpdateMode.OnPropertyChanged);
            txtTienSuBenhGd.DataBindings.Add("Text", _viewModel, nameof(_viewModel.TienSuBenhGd), false, DataSourceUpdateMode.OnPropertyChanged);
            txtDiUngThuoc.DataBindings.Add("Text", _viewModel, nameof(_viewModel.DiUngThuoc), false, DataSourceUpdateMode.OnPropertyChanged);

            _viewModel.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(_viewModel.IsEditMode))
                {
                    ApplyEditMode(_viewModel.IsEditMode);
                }
            };
        }

        private void ApplyProfileMode()
        {
            grpEmployee.Visible = _viewModel.IsEmployeeProfile;
            grpPatient.Visible = _viewModel.IsPatientProfile;
        }

        private void ApplyEditMode(bool isEdit)
        {
            txtHoTen.ReadOnly = !isEdit;
            txtEmpPhai.ReadOnly = !isEdit;
            dtpEmpNgaySinh.Enabled = isEdit;
            txtEmpCccd.ReadOnly = !isEdit;
            txtVaiTro.ReadOnly = !isEdit;
            txtChuyenKhoa.ReadOnly = !isEdit;
            txtSoDt.ReadOnly = !isEdit;
            txtQueQuan.ReadOnly = !isEdit;

            txtTenBn.ReadOnly = !isEdit;
            txtPhai.ReadOnly = !isEdit;
            dtpNgaySinh.Enabled = isEdit;
            txtCccd.ReadOnly = !isEdit;
            txtSoNha.ReadOnly = !isEdit;
            txtTenDuong.ReadOnly = !isEdit;
            txtQuanHuyen.ReadOnly = !isEdit;
            txtTinhTp.ReadOnly = !isEdit;
            txtTienSuBenh.ReadOnly = !isEdit;
            txtTienSuBenhGd.ReadOnly = !isEdit;
            txtDiUngThuoc.ReadOnly = !isEdit;

            btnEdit.Visible = !isEdit;
            btnSave.Visible = isEdit;
            btnCancel.Visible = isEdit;
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            _viewModel.BeginEdit();
        }

        private async void BtnSave_Click(object? sender, EventArgs e)
        {
            await _viewModel.SaveAsync();
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            _viewModel.CancelEdit();
        }

        private void OnErrorOccurred(object? sender, string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void OnSuccessOccurred(object? sender, string message)
        {
            MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _viewModel.ErrorOccurred -= OnErrorOccurred;
            _viewModel.SuccessOccurred -= OnSuccessOccurred;
            base.OnFormClosing(e);
        }
    }
}
