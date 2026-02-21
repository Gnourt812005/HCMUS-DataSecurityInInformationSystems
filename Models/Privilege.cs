namespace oracle_access_control.Models
{
    public class Privilege
    {
        // Ví dụ: "SELECT ON HR.EMPLOYEES"
        public string PrivilegeSql { get; set; } = string.Empty;

        // Note: Privileges use GRANT OPTION (not ADMIN OPTION - that's for roles)
        public bool WithGrantOption { get; set; }
    }
}