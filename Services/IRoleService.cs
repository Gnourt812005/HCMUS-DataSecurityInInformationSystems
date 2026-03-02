using oracle_access_control.Models;

namespace oracle_access_control.Services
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
    }
}

