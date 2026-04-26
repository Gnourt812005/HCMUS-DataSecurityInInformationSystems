using oracle_winform.Types;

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
        public string? ChucVu { get; set; }
        public string? MaKhoa { get; set; }
        public string? MaChiNhanh { get; set; }
       
    }

    public class EmployeeList
    {
        public List<Employee> Items { get; set; } = new();
        public PaginationInfo Pagination { get; set; } = new();
    }

    public enum ChucVu
    {
        GD,
        LD,
        NV
    }

    public enum MaKhoa
    {
        TH,
        TK,
        TM
    }

    public enum ChiNhanh
    {
        HCM,
        HP,
        HN
    }
}




