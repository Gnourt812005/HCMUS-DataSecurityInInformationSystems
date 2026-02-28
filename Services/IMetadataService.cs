using oracle_access_control.Models;

namespace oracle_access_control.Services
{
    public interface IMetadataService
    {
        Task<List<DatabaseObject>> GetAllDatabaseObjectsAsync();
        Task<List<TableColumn>> GetTableColumnsAsync(string tableName);
        Task<List<Privilege>> GetExistingPrivilegesAsync(string grantee);
    }
}
