using oracle_winform.Models;
using oracle_winform.Types;

namespace oracle_winform.Services
{
    public interface IMetadataService
    {
        Task<(List<DatabaseObject> Objects, PaginationInfo Pagination)> GetAllDatabaseObjectsAsync(
            string? searchTerm = null,
            string? objectType = null,
            string scope = "USER",
            int page = 1,
            int pageSize = 50);
        Task<List<TableColumn>> GetTableColumnsAsync(string tableName);
        Task<List<Privilege>> GetExistingPrivilegesAsync(string grantee);
        Task<List<string>> GetDefaultTablespacesAsync();
        Task<List<string>> GetTemporaryTablespacesAsync();
    }
}
