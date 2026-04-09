using oracle_winform.Types;

namespace oracle_winform.Models.Prescription
{
    public class PrescriptionList
    {
        public List<Prescription> Items { get; set; } = new();
        public PaginationInfo Pagination { get; set; } = new();
    }
}
