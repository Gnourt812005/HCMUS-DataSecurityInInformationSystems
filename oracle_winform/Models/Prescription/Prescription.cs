namespace oracle_winform.Models.Prescription
{
    public class Prescription
    {
        public int MaHsba { get; set; }
        public DateTime NgayDt { get; set; }
        public string TenThuoc { get; set; } = string.Empty;
        public string? LieuDung { get; set; }
    }
}
