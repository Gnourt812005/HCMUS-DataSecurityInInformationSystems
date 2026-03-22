namespace oracle_winform.Services.PersonalInfo
{
    public enum PersonalProfileType
    {
        Patient = 0,
        Employee = 1
    }

    public class MockPersonalInfoService
    {
        private readonly Dictionary<PersonalProfileType, PersonalInfoMockModel> _data = new()
        {
            [PersonalProfileType.Employee] = new PersonalInfoMockModel
            {
                ProfileType = PersonalProfileType.Employee,
                MaNv = 101,
                HoTen = "Nguyễn Văn Bác Sĩ",
                Phai = "Nam",
                NgaySinh = new DateTime(1988, 4, 12),
                Cccd = "079111222333",
                VaiTro = "Bác sĩ",
                ChuyenKhoa = "Tim mạch",
                SoDt = "0901234567",
                QueQuan = "TP.HCM"
            },
            [PersonalProfileType.Patient] = new PersonalInfoMockModel
            {
                ProfileType = PersonalProfileType.Patient,
                MaBn = 2001,
                TenBn = "Trần Thị Bệnh Nhân",
                Phai = "Nữ",
                NgaySinh = new DateTime(1998, 8, 20),
                Cccd = "079888999000",
                SoNha = "25",
                TenDuong = "Nguyễn Huệ",
                QuanHuyen = "Quận 1",
                TinhTp = "TP.HCM",
                TienSuBenh = "Hen suyễn nhẹ.",
                TienSuBenhGd = "Gia đình có tiền sử tăng huyết áp.",
                DiUngThuoc = "Dị ứng Penicillin"
            }
        };

        public Task<PersonalInfoMockModel> GetCurrentAsync(PersonalProfileType profileType)
        {
            return Task.FromResult(Clone(_data[profileType]));
        }

        public Task SaveAsync(PersonalProfileType profileType, PersonalInfoMockModel updated)
        {
            updated.ProfileType = profileType;
            _data[profileType] = Clone(updated);
            return Task.CompletedTask;
        }

        private static PersonalInfoMockModel Clone(PersonalInfoMockModel model)
        {
            return new PersonalInfoMockModel
            {
                ProfileType = model.ProfileType,

                MaNv = model.MaNv,
                HoTen = model.HoTen,
                Phai = model.Phai,
                NgaySinh = model.NgaySinh,
                Cccd = model.Cccd,
                VaiTro = model.VaiTro,
                ChuyenKhoa = model.ChuyenKhoa,
                SoDt = model.SoDt,
                QueQuan = model.QueQuan,

                MaBn = model.MaBn,
                TenBn = model.TenBn,
                SoNha = model.SoNha,
                TenDuong = model.TenDuong,
                QuanHuyen = model.QuanHuyen,
                TinhTp = model.TinhTp,
                TienSuBenh = model.TienSuBenh,
                TienSuBenhGd = model.TienSuBenhGd,
                DiUngThuoc = model.DiUngThuoc
            };
        }
    }

    public class PersonalInfoMockModel
    {
        public PersonalProfileType ProfileType { get; set; }

        // Common / base fields
        public string Phai { get; set; } = string.Empty;
        public DateTime NgaySinh { get; set; }
        public string Cccd { get; set; } = string.Empty;

        // Employee fields
        public int MaNv { get; set; }
        public string HoTen { get; set; } = string.Empty;
        public string VaiTro { get; set; } = string.Empty;
        public string ChuyenKhoa { get; set; } = string.Empty;
        public string SoDt { get; set; } = string.Empty;
        public string QueQuan { get; set; } = string.Empty;

        // Patient fields
        public int MaBn { get; set; }
        public string TenBn { get; set; } = string.Empty;
        public string SoNha { get; set; } = string.Empty;
        public string TenDuong { get; set; } = string.Empty;
        public string QuanHuyen { get; set; } = string.Empty;
        public string TinhTp { get; set; } = string.Empty;
        public string TienSuBenh { get; set; } = string.Empty;
        public string TienSuBenhGd { get; set; } = string.Empty;
        public string DiUngThuoc { get; set; } = string.Empty;
    }
}
