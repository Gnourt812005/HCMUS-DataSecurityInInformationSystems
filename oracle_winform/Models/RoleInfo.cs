namespace oracle_winform.Models
{
    public class RoleInfo
    {
        public string Role { get; set; } = string.Empty;
        public DateTime Created { get; set; }
        public bool HasPassword { get; set; }
        public int UserCount { get; set; }
        public int SysPrivCount { get; set; }
        public int ObjPrivCount { get; set; }
        public List<SystemPrivilege> SystemPrivileges { get; set; } = new();
        public List<ObjectPrivilege> ObjectPrivileges { get; set; } = new();
    }

    public class SystemPrivilege
    {
        public string Privilege { get; set; } = string.Empty;
        public string AdminOption { get; set; } = string.Empty;
    }

    public class ObjectPrivilege
    {
        public string Owner { get; set; } = string.Empty;
        public string TableName { get; set; } = string.Empty;
        public string ColumnName { get; set; } = string.Empty;
        public string Privilege { get; set; } = string.Empty;
        public string Grantable { get; set; } = string.Empty;
    }
}
