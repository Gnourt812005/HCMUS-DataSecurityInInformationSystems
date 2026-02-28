using oracle_access_control.Models;

namespace oracle_access_control.Services
{
    public interface IOracleService
    {
        Task<(bool Success, string Message)> TestConnectionAsync(OracleConnectionConfig config);

        // Object Privileges (TABLE/VIEW)
        Task RevokeObjectPrivilegeFromUserAsync(string username, string objectName, string privilege);

        // Role Assignment to User
        Task GrantRoleToUserAsync(string username, string roleName, bool withAdmin);
        Task RevokeRoleFromUserAsync(string username, string roleName);

        // System Privileges
        Task GrantSystemPrivilegeToUserAsync(string username, string privilegeName, bool withAdmin);
        Task RevokeSystemPrivilegeFromUserAsync(string username, string privilegeName);

        // Query Methods
        Task<List<DatabaseObject>> GetAllDatabaseObjectsAsync();
        Task<List<TableColumn>> GetTableColumnsAsync(string tableName);
        Task<List<Privilege>> GetExistingUserPrivilegesAsync(string username);
    }
}
