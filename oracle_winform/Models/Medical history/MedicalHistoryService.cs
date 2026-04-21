using oracle_winform.Types;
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
        public int? MaKtv { get; set; }
        public string? KetQua { get; set; }
    }

    public class MedicalHistoryServiceList
    {
        public List<MedicalHistoryService> Items { get; set; } = new List<MedicalHistoryService>();
        public PaginationInfo Pagination { get; set; } = new PaginationInfo();
    }
}
