namespace oracle_winform.Models
{
    /// <summary>
    /// Represents a role assigned to a user
    /// </summary>
    public class UserRole
    {
        public string RoleName { get; set; } = string.Empty;
        public bool HasAdminOption { get; set; }
    }
}
