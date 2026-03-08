using oracle_winform.Models;
using oracle_winform.Types;

namespace oracle_winform.Services
{
    public interface IRoleService
    {
        Task<(List<Role> Roles, PaginationInfo Pagination)> GetRolesAsync(
            string? search = null,
            int page = 1,
            int pageSize = 20);
        Task<RoleInfo> GetRoleInfoAsync(string roleName);
        Task CreateRoleAsync(string roleName, string? password = null);
        Task DeleteRoleAsync(string roleName);
        Task UpdateRolePasswordAsync(string roleName, string? password = null);
        
        // New methods for role selection during login
        Task<(List<UserRole> Roles, PaginationInfo Pagination)> GetUserRolesAsync(
            string username,
            string? search = null,
            int page = 1,
            int pageSize = 20);
        Task SetRoleAsync(string roleName, string? password = null);
    }
}
