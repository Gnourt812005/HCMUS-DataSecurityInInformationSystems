using oracle_winform.Types;
using System;
using System.Collections.Generic;
using System.Text;

namespace oracle_winform.Models.Medical_history
{
    public class MedicalHistoryList
    {
        public List<MedicalHistory> Items { get; set; } = new();
        public PaginationInfo Pagination { get; set; } = new();
    }
}
