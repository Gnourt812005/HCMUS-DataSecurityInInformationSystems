using oracle_winform.Types;

namespace oracle_winform.Models.Patient
{
    public class PatientList
    {
        public List<Patient> Items { get; set; } = new();
        public PaginationInfo Pagination { get; set; } = new();
    }
}
