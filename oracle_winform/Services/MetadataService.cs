using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using oracle_winform.Models;
using oracle_winform.Models.Enums;
using oracle_winform.Types;
using System.Data;

namespace oracle_winform.Services
{
    public class MetadataService : IMetadataService
    {
        private readonly IOracleService _oracleService;

        public MetadataService(IOracleService oracleService)
        {
            _oracleService = oracleService;
            System.Diagnostics.Debug.WriteLine("[MetadataService] Instance created");
        }

        public async Task<(List<DatabaseObject> Objects, PaginationInfo Pagination)> GetAllDatabaseObjectsAsync(
            string? searchTerm = null,
            string? objectType = null,
            string scope = "USER",
            int page = 1,
            int pageSize = 50)
        {
            System.Diagnostics.Debug.WriteLine("==========================================");
            System.Diagnostics.Debug.WriteLine($"[MetadataService] GetAllDatabaseObjectsAsync called");
            System.Diagnostics.Debug.WriteLine($"[MetadataService] Search: '{searchTerm}', Type: '{objectType}', Scope: '{scope}', Page: {page}, Size: {pageSize}");
            
            var connection = _oracleService.GetConnection();
            
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            var objects = new List<DatabaseObject>();
            var pagination = new PaginationInfo { CurrentPage = page, PageSize = pageSize };

            try
            {
                using var cmd = new OracleCommand("SYS.PKG_USER_ROLE_MGMT.sp_GetAllObjects", connection);
                cmd.CommandType = CommandType.StoredProcedure;

                var cursorParam = cmd.Parameters.Add("p_cursor", OracleDbType.RefCursor);
                cursorParam.Direction = ParameterDirection.Output;
                
                cmd.Parameters.Add("p_search", OracleDbType.Varchar2).Value = (object?)searchTerm ?? DBNull.Value;
                cmd.Parameters.Add("p_object_type", OracleDbType.Varchar2).Value = (object?)objectType ?? DBNull.Value;
                cmd.Parameters.Add("p_scope", OracleDbType.Varchar2).Value = scope;
                cmd.Parameters.Add("p_page", OracleDbType.Int32).Value = page;
                cmd.Parameters.Add("p_size", OracleDbType.Int32).Value = pageSize;

                System.Diagnostics.Debug.WriteLine("[MetadataService] Executing SYS.PKG_USER_ROLE_MGMT.sp_GetAllObjects...");
                await cmd.ExecuteNonQueryAsync();

                using var reader = ((OracleRefCursor)cursorParam.Value).GetDataReader();
                
                int totalCount = 0;
                
                while (await reader.ReadAsync())
                {
                    // Extract total_count from first row
                    if (totalCount == 0 && !reader.IsDBNull(reader.GetOrdinal("total_count")))
                    {
                        totalCount = reader.GetInt32(reader.GetOrdinal("total_count"));
                        System.Diagnostics.Debug.WriteLine($"[MetadataService] Total objects matching criteria: {totalCount}");
                    }
                    
                    var owner = reader.GetString(reader.GetOrdinal("owner"));
                    var objectName = reader.GetString(reader.GetOrdinal("object_name"));
                    var objectTypeStr = reader.GetString(reader.GetOrdinal("object_type"));

                    var obj = new DatabaseObject
                    {
                        Owner = owner,
                        Name = objectName,
                        Type = ParseObjectType(objectTypeStr)
                    };
                    
                    objects.Add(obj);
                }
                
                pagination.TotalItems = totalCount;
                
                System.Diagnostics.Debug.WriteLine($"[MetadataService] Fetched {objects.Count} database objects");
                System.Diagnostics.Debug.WriteLine($"[MetadataService] Pagination - Current: {pagination.CurrentPage}, Total Pages: {pagination.TotalPages}, Total Items: {pagination.TotalItems}");
                System.Diagnostics.Debug.WriteLine("==========================================");
            }
            catch (OracleException ex)
            {
                System.Diagnostics.Debug.WriteLine($"[MetadataService] Failed to get objects: {ex.Message}");
                throw new InvalidOperationException($"Failed to get database objects: {ex.Message}", ex);
            }

            return (objects, pagination);
        }

        private DatabaseObjectType ParseObjectType(string typeStr)
        {
            return typeStr switch
            {
                "TABLE" => DatabaseObjectType.Table,
                "VIEW" => DatabaseObjectType.View,
                "MATERIALIZED VIEW" => DatabaseObjectType.MaterializedView,
                "SEQUENCE" => DatabaseObjectType.Sequence,
                "PROCEDURE" => DatabaseObjectType.Procedure,
                "FUNCTION" => DatabaseObjectType.Function,
                "PACKAGE" => DatabaseObjectType.Package,
                _ => DatabaseObjectType.Table
            };
        }

        public async Task<List<TableColumn>> GetTableColumnsAsync(string tableName)
        {
            System.Diagnostics.Debug.WriteLine($"[MetadataService] GetTableColumnsAsync called - Table: {tableName}");
            
            var connection = _oracleService.GetConnection();
            
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            var columns = new List<TableColumn>();

            try
            {
                // Extract table name from qualified name (e.g., "OWNER.TABLE_NAME" -> "TABLE_NAME")
                string actualTableName = tableName;
                if (tableName.Contains('.'))
                {
                    var parts = tableName.Split('.');
                    actualTableName = parts[1];
                }

                using var cmd = new OracleCommand("SYS.PKG_USER_ROLE_MGMT.sp_GetColumns", connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("p_table_name", OracleDbType.Varchar2).Value = actualTableName;
                
                var cursorParam = cmd.Parameters.Add("p_cursor", OracleDbType.RefCursor);
                cursorParam.Direction = ParameterDirection.Output;

                await cmd.ExecuteNonQueryAsync();

                using var reader = ((OracleRefCursor)cursorParam.Value).GetDataReader();
                
                while (await reader.ReadAsync())
                {
                    columns.Add(new TableColumn
                    {
                        Name = reader.GetString(0),
                        DataType = reader.GetString(1),
                        Nullable = reader.GetString(2) == "Y"
                    });
                }
                
                System.Diagnostics.Debug.WriteLine($"[MetadataService] ? Fetched {columns.Count} columns for table '{tableName}'");
            }
            catch (OracleException ex)
            {
                System.Diagnostics.Debug.WriteLine($"[MetadataService] ? Failed to get columns: {ex.Message}");
                throw new InvalidOperationException($"Failed to get columns for table '{tableName}': {ex.Message}", ex);
            }

            return columns;
        }

        public async Task<List<Privilege>> GetExistingPrivilegesAsync(string grantee)
        {
            System.Diagnostics.Debug.WriteLine($"[MetadataService] GetExistingPrivilegesAsync called - Grantee: {grantee}");
            
            var connection = _oracleService.GetConnection();
            
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            var privileges = new List<Privilege>();

            try
            {
                using var cmd = new OracleCommand("SYS.PKG_USER_ROLE_MGMT.sp_GetExistingPrivs", connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("p_grantee", OracleDbType.Varchar2).Value = grantee;
                
                var cursorParam = cmd.Parameters.Add("p_cursor", OracleDbType.RefCursor);
                cursorParam.Direction = ParameterDirection.Output;

                await cmd.ExecuteNonQueryAsync();

                using var reader = ((OracleRefCursor)cursorParam.Value).GetDataReader();
                
                while (await reader.ReadAsync())
                {
                    var privilege = reader.GetString(0);
                    var owner = reader.GetString(1);
                    var tableName = reader.GetString(2);
                    var grantable = reader.GetString(3);

                    privileges.Add(new Privilege
                    {
                        PrivilegeSql = $"{privilege} ON {owner}.{tableName}",
                        WithGrantOption = grantable == "YES"
                    });
                }
                
                System.Diagnostics.Debug.WriteLine($"[MetadataService] ? Fetched {privileges.Count} privileges for '{grantee}'");
            }
            catch (OracleException ex)
            {
                System.Diagnostics.Debug.WriteLine($"[MetadataService] ? Failed to get privileges: {ex.Message}");
                throw new InvalidOperationException($"Failed to get existing privileges for '{grantee}': {ex.Message}", ex);
            }

            return privileges;
        }

        public async Task<List<string>> GetDefaultTablespacesAsync()
        {
            System.Diagnostics.Debug.WriteLine("[MetadataService] GetDefaultTablespacesAsync called");

            var connection = _oracleService.GetConnection();

            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            var tablespaces = new List<string>();

            try
            {
                using var cmd = new OracleCommand("SYS.PKG_USER_ROLE_MGMT.sp_GetTablespaces", connection);
                cmd.CommandType = CommandType.StoredProcedure;

                var cursorParam = cmd.Parameters.Add("p_cursor", OracleDbType.RefCursor);
                cursorParam.Direction = ParameterDirection.Output;

                await cmd.ExecuteNonQueryAsync();

                using var reader = ((OracleRefCursor)cursorParam.Value).GetDataReader();

                while (await reader.ReadAsync())
                {
                    tablespaces.Add(reader.GetString(0));
                }

                System.Diagnostics.Debug.WriteLine($"[MetadataService] ✅ Fetched {tablespaces.Count} default tablespaces");
            }
            catch (OracleException ex)
            {
                System.Diagnostics.Debug.WriteLine($"[MetadataService] ❌ Failed to get tablespaces: {ex.Message}");
                throw new InvalidOperationException($"Failed to get default tablespaces: {ex.Message}", ex);
            }

            return tablespaces;
        }

        public async Task<List<string>> GetTemporaryTablespacesAsync()
        {
            System.Diagnostics.Debug.WriteLine("[MetadataService] GetTemporaryTablespacesAsync called");

            var connection = _oracleService.GetConnection();

            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            var tablespaces = new List<string>();

            try
            {
                using var cmd = new OracleCommand("SYS.PKG_USER_ROLE_MGMT.sp_GetTemporaryTablespaces", connection);
                cmd.CommandType = CommandType.StoredProcedure;

                var cursorParam = cmd.Parameters.Add("p_cursor", OracleDbType.RefCursor);
                cursorParam.Direction = ParameterDirection.Output;

                await cmd.ExecuteNonQueryAsync();

                using var reader = ((OracleRefCursor)cursorParam.Value).GetDataReader();

                while (await reader.ReadAsync())
                {
                    tablespaces.Add(reader.GetString(0));
                }

                System.Diagnostics.Debug.WriteLine($"[MetadataService] ✅ Fetched {tablespaces.Count} temporary tablespaces");
            }
            catch (OracleException ex)
            {
                System.Diagnostics.Debug.WriteLine($"[MetadataService] ❌ Failed to get temporary tablespaces: {ex.Message}");
                throw new InvalidOperationException($"Failed to get temporary tablespaces: {ex.Message}", ex);
            }

            return tablespaces;
        }
    }
}
