using CommunityToolkit.Mvvm.ComponentModel;
using oracle_winform.Services.PersonalInfo;

namespace oracle_winform.ViewModels.PersonalInfo
{
    public partial class PersonalInfoViewModel : BaseViewModel
    {
        private readonly MockPersonalInfoService _service;
        private readonly PersonalProfileType _profileType;
        private PersonalInfoMockModel? _original;

        [ObservableProperty]
        private bool isPatientProfile;

        [ObservableProperty]
        private bool isEmployeeProfile;

        // Employee
        [ObservableProperty] private int maNv;
        [ObservableProperty] private string hoTen = string.Empty;
        [ObservableProperty] private string phai = string.Empty;
        [ObservableProperty] private DateTime ngaySinh = DateTime.Today;
        [ObservableProperty] private string cccd = string.Empty;
        [ObservableProperty] private string vaiTro = string.Empty;
        [ObservableProperty] private string chuyenKhoa = string.Empty;
        [ObservableProperty] private string soDt = string.Empty;
        [ObservableProperty] private string queQuan = string.Empty;

        // Patient
        [ObservableProperty] private int maBn;
        [ObservableProperty] private string tenBn = string.Empty;
        [ObservableProperty] private string soNha = string.Empty;
        [ObservableProperty] private string tenDuong = string.Empty;
        [ObservableProperty] private string quanHuyen = string.Empty;
        [ObservableProperty] private string tinhTp = string.Empty;
        [ObservableProperty] private string tienSuBenh = string.Empty;
        [ObservableProperty] private string tienSuBenhGd = string.Empty;
        [ObservableProperty] private string diUngThuoc = string.Empty;

        [ObservableProperty]
        private bool isEditMode;

        public event EventHandler<string>? ErrorOccurred;
        public event EventHandler<string>? SuccessOccurred;

        public PersonalInfoViewModel(MockPersonalInfoService service, PersonalProfileType profileType)
        {
            _service = service;
            _profileType = profileType;

            IsPatientProfile = _profileType == PersonalProfileType.Patient;
            IsEmployeeProfile = _profileType == PersonalProfileType.Employee;
            Title = "Thông tin cá nhân";
        }

        public async Task LoadAsync()
        {
            try
            {
                var data = await _service.GetCurrentAsync(_profileType);
                _original = data;

                if (IsEmployeeProfile)
                {
                    MaNv = data.MaNv;
                    HoTen = data.HoTen;
                    Phai = data.Phai;
                    NgaySinh = data.NgaySinh;
                    Cccd = data.Cccd;
                    VaiTro = data.VaiTro;
                    ChuyenKhoa = data.ChuyenKhoa;
                    SoDt = data.SoDt;
                    QueQuan = data.QueQuan;
                }
                else
                {
                    MaBn = data.MaBn;
                    TenBn = data.TenBn;
                    Phai = data.Phai;
                    NgaySinh = data.NgaySinh;
                    Cccd = data.Cccd;
                    SoNha = data.SoNha;
                    TenDuong = data.TenDuong;
                    QuanHuyen = data.QuanHuyen;
                    TinhTp = data.TinhTp;
                    TienSuBenh = data.TienSuBenh;
                    TienSuBenhGd = data.TienSuBenhGd;
                    DiUngThuoc = data.DiUngThuoc;
                }

                IsEditMode = false;
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Failed to load personal info: {ex.Message}");
            }
        }

        public void BeginEdit()
        {
            IsEditMode = true;
        }

        public void CancelEdit()
        {
            if (_original == null) return;

            if (IsEmployeeProfile)
            {
                MaNv = _original.MaNv;
                HoTen = _original.HoTen;
                Phai = _original.Phai;
                NgaySinh = _original.NgaySinh;
                Cccd = _original.Cccd;
                VaiTro = _original.VaiTro;
                ChuyenKhoa = _original.ChuyenKhoa;
                SoDt = _original.SoDt;
                QueQuan = _original.QueQuan;
            }
            else
            {
                MaBn = _original.MaBn;
                TenBn = _original.TenBn;
                Phai = _original.Phai;
                NgaySinh = _original.NgaySinh;
                Cccd = _original.Cccd;
                SoNha = _original.SoNha;
                TenDuong = _original.TenDuong;
                QuanHuyen = _original.QuanHuyen;
                TinhTp = _original.TinhTp;
                TienSuBenh = _original.TienSuBenh;
                TienSuBenhGd = _original.TienSuBenhGd;
                DiUngThuoc = _original.DiUngThuoc;
            }

            IsEditMode = false;
        }

        public async Task SaveAsync()
        {
            try
            {
                var updated = new PersonalInfoMockModel { ProfileType = _profileType };

                if (IsEmployeeProfile)
                {
                    updated.MaNv = MaNv;
                    updated.HoTen = HoTen;
                    updated.Phai = Phai;
                    updated.NgaySinh = NgaySinh;
                    updated.Cccd = Cccd;
                    updated.VaiTro = VaiTro;
                    updated.ChuyenKhoa = ChuyenKhoa;
                    updated.SoDt = SoDt;
                    updated.QueQuan = QueQuan;
                }
                else
                {
                    updated.MaBn = MaBn;
                    updated.TenBn = TenBn;
                    updated.Phai = Phai;
                    updated.NgaySinh = NgaySinh;
                    updated.Cccd = Cccd;
                    updated.SoNha = SoNha;
                    updated.TenDuong = TenDuong;
                    updated.QuanHuyen = QuanHuyen;
                    updated.TinhTp = TinhTp;
                    updated.TienSuBenh = TienSuBenh;
                    updated.TienSuBenhGd = TienSuBenhGd;
                    updated.DiUngThuoc = DiUngThuoc;
                }

                await _service.SaveAsync(_profileType, updated);
                _original = updated;
                IsEditMode = false;
                SuccessOccurred?.Invoke(this, "Đã lưu thông tin cá nhân.");
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Failed to save personal info: {ex.Message}");
            }
        }
    }
}
