using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using oracle_access_control.Models;
using System.Data;

namespace oracle_access_control.Services
{
    public class MetadataService : IMetadataService
    {
        private readonly IOracleService _oracleService;

        public MetadataService(IOracleService oracleService)
        {
            _oracleService = oracleService;
            System.Diagnostics.Debug.WriteLine("[MetadataService] Instance created");
        }

        public async Task<List<DatabaseObject>> GetAllDatabaseObjectsAsync()
        {
            System.Diagnostics.Debug.WriteLine("[MetadataService] GetAllDatabaseObjectsAsync called");
            
            var connection = _oracleService.GetConnection();
            
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            var objects = new List<DatabaseObject>();

            try
            {
                using var cmd = new OracleCommand("PKG_USER_ROLE_MGMT.sp_GetAllObjects", connection);
                cmd.CommandType = CommandType.StoredProcedure;

                var cursorParam = cmd.Parameters.Add("p_cursor", OracleDbType.RefCursor);
                cursorParam.Direction = ParameterDirection.Output;

                System.Diagnostics.Debug.WriteLine("[MetadataService] Executing PKG_USER_ROLE_MGMT.sp_GetAllObjects...");
                await cmd.ExecuteNonQueryAsync();

                using var reader = ((OracleRefCursor)cursorParam.Value).GetDataReader();
                
                int count = 0;
                while (await reader.ReadAsync())
                {
                    count++;
                    
                    var owner = reader.GetString(0);
                    var objectName = reader.GetString(1);
                    var objectType = reader.GetString(2);

                    var obj = new DatabaseObject
                    {
                        Name = $"{owner}.{objectName}",
                        Type = objectType == "TABLE" ? DatabaseObjectType.Table : DatabaseObjectType.View
                    };
                    
                    objects.Add(obj);
                }
                
                System.Diagnostics.Debug.WriteLine($"[MetadataService] ? Fetched {objects.Count} database objects");
            }
            catch (OracleException ex)
            {
                System.Diagnostics.Debug.WriteLine($"[MetadataService] ? Failed to get objects: {ex.Message}");
                throw new InvalidOperationException($"Failed to get database objects: {ex.Message}", ex);
            }

            return objects;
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

                using var cmd = new OracleCommand("PKG_USER_ROLE_MGMT.sp_GetColumns", connection);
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
                using var cmd = new OracleCommand("PKG_USER_ROLE_MGMT.sp_GetExistingPrivs", connection);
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
    }
}
