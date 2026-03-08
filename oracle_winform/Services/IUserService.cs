using oracle_winform.Models;
using oracle_winform.Types;

namespace oracle_winform.Services
{
    public interface IUserService
    {
        Task<(List<User> Users, PaginationInfo Pagination)> GetUsersAsync(
            string? search = null,
            string? roleName = null,
            int page = 1,
            int pageSize = 20);
        Task CreateUserAsync(string username, string password, string? defaultTablespace = null, string? temporaryTablespace = null);
        Task UpdateUserAsync(string username, string? password = null, string? defaultTablespace = null, string? temporaryTablespace = null);
        Task DeleteUserAsync(string username);
        Task GrantPrivilegeToUserAsync(string username, string privilege, bool withGrantOption);
    }
}
