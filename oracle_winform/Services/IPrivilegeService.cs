namespace oracle_winform.Services
{
    public interface IPrivilegeService
    {
        Task GrantObjectPrivilegeAsync(string grantee, string objectName, string privilege, bool withGrant);
        Task GrantColumnPrivilegeAsync(string grantee, string tableName, string columnName, string privilege, bool withGrant);
        Task RevokeObjectPrivilegeAsync(string grantee, string objectName, string privilege);
        Task GrantRoleToUserAsync(string username, string roleName, bool withAdmin);
        Task RevokeRoleFromUserAsync(string username, string roleName);
        Task GrantSystemPrivilegeAsync(string username, string privilegeName, bool withAdmin);
        Task RevokeSystemPrivilegeAsync(string username, string privilegeName);
        Task<List<Models.SystemPrivilege>> GetUserSystemPrivilegesAsync(string username);
        Task<(List<string> Privileges, Types.PaginationInfo Pagination)> GetAllSystemPrivilegesAsync(int page = 1, int pageSize = 50);
    }
}
