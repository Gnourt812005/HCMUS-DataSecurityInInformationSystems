using System;
using System.Collections.Generic;
using System.Text;

namespace oracle_winform.Models.Medical_history
{
    public class MedicalHistoryService
    {
        public int MaHsba { get; set; }
        public string? LoaiDv { get; set; }
        public DateTime NgayDv { get; set; }
        public int MaKtv { get; set; }
        public string? KetQua { get; set; }
    }
}
