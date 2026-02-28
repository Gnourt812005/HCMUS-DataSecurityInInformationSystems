using oracle_access_control.Models;

namespace oracle_access_control.Services
{
    public interface IOracleService
    {
        Task<(bool Success, string Message)> TestConnectionAsync(OracleConnectionConfig config);

        Task CreateRoleAsync(string roleName);
        Task DropRoleAsync(string roleName);
        Task GrantRoleAsync(string parentRole, string childRole, bool withAdmin);
        Task RevokeRoleAsync(string parentRole, string childRole);
        Task GrantPrivilegeAsync(string roleName, Privilege privilege);
        Task RevokePrivilegeAsync(string roleName, Privilege privilege);
        Task<List<Role>> GetAllRolesAsync();
        Task<List<Role>> GetRoleHierarchyAsync(string roleName);
        Task<List<Privilege>> GetRolePrivilegesAsync(string roleName);
        
        //USER
        Task CreateUserAsync(string username, string password);
        Task DropUserAsync(string username);
        Task AlterUserAsync(string username, string password);
        Task<List<User>> GetUsersAsync();
        Task GrantToUserAsync(string username, string privilege, bool withGrantOption);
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
