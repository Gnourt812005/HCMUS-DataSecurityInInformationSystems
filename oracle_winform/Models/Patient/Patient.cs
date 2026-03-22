namespace oracle_winform.Models.Patient
{
    public class Patient
    {
        public int MaBn { get; set; }
        public string TenBn { get; set; } = string.Empty;
        public string Phai { get; set; } = string.Empty;
        public DateTime NgaySinh { get; set; }
        public string Cccd { get; set; } = string.Empty;

        public string? SoNha { get; set; }
        public string? TenDuong { get; set; }
        public string? QuanHuyen { get; set; }
        public string? TinhTp { get; set; }
        public string? TienSuBenh { get; set; }
        public string? TienSuBenhGd { get; set; }
        public string? DiUngThuoc { get; set; }
    }
}
