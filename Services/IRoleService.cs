using oracle_access_control.Models;

namespace oracle_access_control.Services
{
    public interface IRoleService
    {
        Task<(List<Role> Roles, PaginationInfo Pagination)> GetRolesAsync(int page = 1, int pageSize = 20);
        Task<(List<string> AvailableUsers, List<string> AssignedUsers)> GetRoleDetailAsync(string? roleName = null);
        Task CreateRoleAsync(string roleName, string? password = null);
        Task DeleteRoleAsync(string roleName);
        Task UpdateRolePasswordAsync(string roleName, string? password = null);
    }
}
