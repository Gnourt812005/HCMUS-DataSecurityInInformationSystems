using System;

namespace oracle_winform.Models.Notification
{
    public class Notification
    {
        public int MaTB { get; set; }
        public string NoiDung { get; set; } = string.Empty;
        public DateTime NgayGio { get; set; }
        public string DiaDiem { get; set; } = string.Empty;
    }
}
