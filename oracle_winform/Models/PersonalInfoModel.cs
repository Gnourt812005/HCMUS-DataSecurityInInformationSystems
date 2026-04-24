namespace oracle_winform.Models
{
    public class PersonalInfoModel
    {
        public int MaBn { get; set; }
        public int MaNv { get; set; }
        public string TenBn { get; set; } = string.Empty;
        public string HoTen { get; set; } = string.Empty;
        public string Phai { get; set; } = string.Empty;
        public DateTime NgaySinh { get; set; }
        public string Cccd { get; set; } = string.Empty;
        public string VaiTro { get; set; } = string.Empty;
        public string ChuyenKhoa { get; set; } = string.Empty;
        public string? SoDt { get; set; }
        public string? QueQuan { get; set; }
        public string? SoNha { get; set; }
        public string? TenDuong { get; set; }
        public string? QuanHuyen { get; set; }
        public string? TinhTp { get; set; }
        public string? TienSuBenh { get; set; }
        public string? TienSuBenhGd { get; set; }
        public string? DiUngThuoc { get; set; }
    }
}
