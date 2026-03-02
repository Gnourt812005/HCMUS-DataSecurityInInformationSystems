using oracle_access_control.Models;

namespace oracle_access_control.Services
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
    }
}
