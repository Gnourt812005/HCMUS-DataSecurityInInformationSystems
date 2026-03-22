namespace oracle_winform.Models.Employee
{
    public class Employee
    {
        public int MaNv { get; set; }
        public string HoTen { get; set; } = string.Empty;
        public string Phai { get; set; } = string.Empty;
        public DateTime NgaySinh { get; set; }
        public string Cccd { get; set; } = string.Empty;
        public string? QueQuan { get; set; }
        public string? SoDt { get; set; }
        public string? VaiTro { get; set; }
        public string? ChuyenKhoa { get; set; }
    }
}
