using CommunityToolkit.Mvvm.ComponentModel;
using oracle_winform.Models;
using oracle_winform.Services.PersonalInfo;

namespace oracle_winform.ViewModels.PersonalInfo
{
    public partial class PersonalInfoViewModel : BaseViewModel
    {
        private readonly IPersonalInfoService _service;
        private readonly PersonalProfileType _profileType;
        private readonly string _currentUser;
        private PersonalInfoModel? _original;

        [ObservableProperty]
        private bool isPatientProfile;

        [ObservableProperty]
        private bool isEmployeeProfile;

        [ObservableProperty] private int maNv;
        [ObservableProperty] private string hoTen = string.Empty;
        [ObservableProperty] private string phai = string.Empty;
        [ObservableProperty] private DateTime ngaySinh = DateTime.Today;
        [ObservableProperty] private string cccd = string.Empty;
        [ObservableProperty] private string vaiTro = string.Empty;
        [ObservableProperty] private string chuyenKhoa = string.Empty;
        [ObservableProperty] private string soDt = string.Empty;
        [ObservableProperty] private string queQuan = string.Empty;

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

        public PersonalInfoViewModel(IPersonalInfoService service, PersonalProfileType profileType, string currentUser)
        {
            _service = service;
            _profileType = profileType;
            _currentUser = currentUser;

            IsPatientProfile = _profileType == PersonalProfileType.Patient;
            IsEmployeeProfile = _profileType == PersonalProfileType.Employee;
            Title = "Thông tin cá nhân";
        }

        public async Task LoadAsync()
        {
            try
            {
                if (IsEmployeeProfile)
                {
                    _original = await _service.GetEmployeePersonalInfoAsync();
                    if (_original != null)
                    {
                        MaNv = _original.MaNv;
                        HoTen = _original.HoTen;
                        Phai = _original.Phai;
                        NgaySinh = _original.NgaySinh;
                        Cccd = _original.Cccd;
                        VaiTro = _original.VaiTro;
                        ChuyenKhoa = _original.ChuyenKhoa ?? string.Empty;
                        SoDt = _original.SoDt ?? string.Empty;
                        QueQuan = _original.QueQuan ?? string.Empty;
                    }
                }
                else
                {
                    _original = await _service.GetPatientPersonalInfoAsync();
                    if (_original != null)
                    {
                        MaBn = _original.MaBn;
                        TenBn = _original.TenBn;
                        Phai = _original.Phai;
                        NgaySinh = _original.NgaySinh;
                        Cccd = _original.Cccd;
                        SoNha = _original.SoNha ?? string.Empty;
                        TenDuong = _original.TenDuong ?? string.Empty;
                        QuanHuyen = _original.QuanHuyen ?? string.Empty;
                        TinhTp = _original.TinhTp ?? string.Empty;
                        TienSuBenh = _original.TienSuBenh ?? string.Empty;
                        TienSuBenhGd = _original.TienSuBenhGd ?? string.Empty;
                        DiUngThuoc = _original.DiUngThuoc ?? string.Empty;
                    }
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

        public async Task SaveAsync()
        {
            try
            {
                if (IsEmployeeProfile)
                {
                    var updated = new PersonalInfoModel
                    {
                        MaNv = MaNv,
                        HoTen = HoTen,
                        Phai = Phai,
                        NgaySinh = NgaySinh,
                        Cccd = Cccd,
                        VaiTro = VaiTro,
                        ChuyenKhoa = ChuyenKhoa,
                        SoDt = string.IsNullOrEmpty(SoDt) ? null : SoDt,
                        QueQuan = string.IsNullOrEmpty(QueQuan) ? null : QueQuan
                    };
                    await _service.UpdateEmployeePersonalInfoAsync(updated);
                }
                else
                {
                    var updated = new PersonalInfoModel
                    {
                        MaBn = MaBn,
                        TenBn = TenBn,
                        Phai = Phai,
                        NgaySinh = NgaySinh,
                        Cccd = Cccd,
                        SoNha = string.IsNullOrEmpty(SoNha) ? null : SoNha,
                        TenDuong = string.IsNullOrEmpty(TenDuong) ? null : TenDuong,
                        QuanHuyen = string.IsNullOrEmpty(QuanHuyen) ? null : QuanHuyen,
                        TinhTp = string.IsNullOrEmpty(TinhTp) ? null : TinhTp,
                        TienSuBenh = string.IsNullOrEmpty(TienSuBenh) ? null : TienSuBenh,
                        TienSuBenhGd = string.IsNullOrEmpty(TienSuBenhGd) ? null : TienSuBenhGd,
                        DiUngThuoc = string.IsNullOrEmpty(DiUngThuoc) ? null : DiUngThuoc
                    };
                    await _service.UpdatePatientPersonalInfoAsync(updated);
                }

                IsEditMode = false;
                SuccessOccurred?.Invoke(this, "Personal information updated successfully");
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Failed to save personal info: {ex.Message}");
            }
        }

        public void CancelEdit()
        {
            if (_original != null)
            {
                if (IsEmployeeProfile)
                {
                    HoTen = _original.HoTen;
                    Phai = _original.Phai;
                    NgaySinh = _original.NgaySinh;
                    VaiTro = _original.VaiTro;
                    ChuyenKhoa = _original.ChuyenKhoa ?? string.Empty;
                    SoDt = _original.SoDt ?? string.Empty;
                    QueQuan = _original.QueQuan ?? string.Empty;
                }
                else
                {
                    TenBn = _original.TenBn;
                    Phai = _original.Phai;
                    NgaySinh = _original.NgaySinh;
                    SoNha = _original.SoNha ?? string.Empty;
                    TenDuong = _original.TenDuong ?? string.Empty;
                    QuanHuyen = _original.QuanHuyen ?? string.Empty;
                    TinhTp = _original.TinhTp ?? string.Empty;
                    TienSuBenh = _original.TienSuBenh ?? string.Empty;
                    TienSuBenhGd = _original.TienSuBenhGd ?? string.Empty;
                    DiUngThuoc = _original.DiUngThuoc ?? string.Empty;
                }
            }

            IsEditMode = false;
        }
    }
}
