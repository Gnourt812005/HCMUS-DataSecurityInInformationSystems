using Oracle.ManagedDataAccess.Client;
using oracle_access_control.Models;
using System.Data;

namespace oracle_access_control.Services
{
    public class OracleService : IOracleService
    {
        private OracleConnection? _connection;

        public void InitializeConnection(OracleConnectionConfig config)
        {
            if (_connection != null && _connection.State == ConnectionState.Open)
            {
                return; // Connection is already open, no need to reinitialize
            }

            var dbaMode = config.IsSysDba ? "DBA Privilege=SYSDBA;" : string.Empty;
            var connectionString = $"Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST={config.Host})(PORT={config.Port}))(CONNECT_DATA=(SERVICE_NAME={config.ServiceName})));User Id={config.Username};Password={config.Password};{dbaMode}";
            _connection = new OracleConnection(connectionString);
            _connection.Open();
        }

        public async Task<(bool Success, string Message)> TestConnectionAsync(OracleConnectionConfig config)
        {
            try
            {
                var dbaMode = config.IsSysDba ? "DBA Privilege=SYSDBA;" : string.Empty;
                var connectionString = $"Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST={config.Host})(PORT={config.Port}))(CONNECT_DATA=(SERVICE_NAME={config.ServiceName})));User Id={config.Username};Password={config.Password};{dbaMode}";

                using var connection = new OracleConnection(connectionString);
                await connection.OpenAsync();

                var version = connection.ServerVersion;
                await connection.CloseAsync();

                return (true, $"Connected successfully! Oracle version: {version}");
            }
            catch (OracleException ex)
            {
                return (false, $"Oracle Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                return (false, $"Connection failed: {ex.Message}");
            }
        }

        public async Task RevokeObjectPrivilegeFromUserAsync(string username, string objectName, string privilege)
        {
            if (_connection == null || _connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Connection not initialized or closed. Call InitializeConnection first.");

            try
            {
                using var cmd = new OracleCommand("sp_RevokeObjectPriv", _connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("p_grantee", OracleDbType.Varchar2).Value = username;
                cmd.Parameters.Add("p_objname", OracleDbType.Varchar2).Value = objectName;
                cmd.Parameters.Add("p_priv", OracleDbType.Varchar2).Value = privilege;

                var statusParam = cmd.Parameters.Add("p_status", OracleDbType.Varchar2, 100);
                statusParam.Direction = ParameterDirection.Output;

                var messageParam = cmd.Parameters.Add("p_message", OracleDbType.Varchar2, 4000);
                messageParam.Direction = ParameterDirection.Output;

                await cmd.ExecuteNonQueryAsync();

                if (statusParam.Value.ToString() != "SUCCESS")
                {
                    throw new InvalidOperationException(messageParam.Value.ToString());
                }
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to revoke object privilege '{privilege}' on '{objectName}' from '{username}': {ex.Message}", ex);
            }
        }

        public async Task GrantRoleToUserAsync(string username, string roleName, bool withAdmin)
        {
            if (_connection == null || _connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Connection not initialized or closed. Call InitializeConnection first.");

            try
            {
                using var cmd = new OracleCommand("sp_GrantRole", _connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("p_grantee", OracleDbType.Varchar2).Value = username;
                cmd.Parameters.Add("p_role_name", OracleDbType.Varchar2).Value = roleName;
                cmd.Parameters.Add("p_with_admin", OracleDbType.Int32).Value = withAdmin ? 1 : 0;

                var statusParam = cmd.Parameters.Add("p_status", OracleDbType.Varchar2, 100);
                statusParam.Direction = ParameterDirection.Output;

                var messageParam = cmd.Parameters.Add("p_message", OracleDbType.Varchar2, 4000);
                messageParam.Direction = ParameterDirection.Output;

                await cmd.ExecuteNonQueryAsync();

                if (statusParam.Value.ToString() != "SUCCESS")
                {
                    throw new InvalidOperationException(messageParam.Value.ToString());
                }
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to grant role '{roleName}' to user '{username}': {ex.Message}", ex);
            }
        }

        public async Task RevokeRoleFromUserAsync(string username, string roleName)
        {
            if (_connection == null || _connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Connection not initialized or closed. Call InitializeConnection first.");

            try
            {
                using var cmd = new OracleCommand("sp_RevokeRole", _connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("p_grantee", OracleDbType.Varchar2).Value = username;
                cmd.Parameters.Add("p_role_name", OracleDbType.Varchar2).Value = roleName;

                var statusParam = cmd.Parameters.Add("p_status", OracleDbType.Varchar2, 100);
                statusParam.Direction = ParameterDirection.Output;

                var messageParam = cmd.Parameters.Add("p_message", OracleDbType.Varchar2, 4000);
                messageParam.Direction = ParameterDirection.Output;

                await cmd.ExecuteNonQueryAsync();

                if (statusParam.Value.ToString() != "SUCCESS")
                {
                    throw new InvalidOperationException(messageParam.Value.ToString());
                }
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to revoke role '{roleName}' from user '{username}': {ex.Message}", ex);
            }
        }

        public async Task GrantSystemPrivilegeToUserAsync(string username, string privilegeName, bool withAdmin)
        {
            if (_connection == null || _connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Connection not initialized or closed. Call InitializeConnection first.");

            try
            {
                using var cmd = new OracleCommand("sp_GrantSystemPriv", _connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("p_grantee", OracleDbType.Varchar2).Value = username;
                cmd.Parameters.Add("p_priv_name", OracleDbType.Varchar2).Value = privilegeName;
                cmd.Parameters.Add("p_with_admin", OracleDbType.Int32).Value = withAdmin ? 1 : 0;

                var statusParam = cmd.Parameters.Add("p_status", OracleDbType.Varchar2, 100);
                statusParam.Direction = ParameterDirection.Output;

                var messageParam = cmd.Parameters.Add("p_message", OracleDbType.Varchar2, 4000);
                messageParam.Direction = ParameterDirection.Output;

                await cmd.ExecuteNonQueryAsync();

                if (statusParam.Value.ToString() != "SUCCESS")
                {
                    throw new InvalidOperationException(messageParam.Value.ToString());
                }
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to grant system privilege '{privilegeName}' to user '{username}': {ex.Message}", ex);
            }
        }

        public async Task RevokeSystemPrivilegeFromUserAsync(string username, string privilegeName)
        {
            if (_connection == null || _connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Connection not initialized or closed. Call InitializeConnection first.");

            try
            {
                using var cmd = new OracleCommand("sp_RevokeSystemPriv", _connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("p_grantee", OracleDbType.Varchar2).Value = username;
                cmd.Parameters.Add("p_priv_name", OracleDbType.Varchar2).Value = privilegeName;

                var statusParam = cmd.Parameters.Add("p_status", OracleDbType.Varchar2, 100);
                statusParam.Direction = ParameterDirection.Output;

                var messageParam = cmd.Parameters.Add("p_message", OracleDbType.Varchar2, 4000);
                messageParam.Direction = ParameterDirection.Output;

                await cmd.ExecuteNonQueryAsync();

                if (statusParam.Value.ToString() != "SUCCESS")
                {
                    throw new InvalidOperationException(messageParam.Value.ToString());
                }
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to revoke system privilege '{privilegeName}' from user '{username}': {ex.Message}", ex);
            }
        }

        public async Task<List<DatabaseObject>> GetAllDatabaseObjectsAsync()
        {
            if (_connection == null || _connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Connection not initialized or closed. Call InitializeConnection first.");

            var objects = new List<DatabaseObject>();

            try
            {
                using var cmd = new OracleCommand("sp_GetAllObjects", _connection);
                cmd.CommandType = CommandType.StoredProcedure;

                var cursorParam = cmd.Parameters.Add("p_cursor", OracleDbType.RefCursor);
                cursorParam.Direction = ParameterDirection.Output;

                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var obj = new DatabaseObject
                    {
                        Name = $"{reader.GetString(0)}.{reader.GetString(1)}" // OWNER.OBJECT_NAME
                    };

                    // Map object_type to DatabaseObjectType enum
                    var objectType = reader.GetString(2);
                    obj.Type = objectType == "TABLE" ? DatabaseObjectType.Table : DatabaseObjectType.View;

                    objects.Add(obj);
                }
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to get database objects: {ex.Message}", ex);
            }

            return objects;
        }

        public async Task<List<TableColumn>> GetTableColumnsAsync(string tableName)
        {
            if (_connection == null || _connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Connection not initialized or closed. Call InitializeConnection first.");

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

                using var cmd = new OracleCommand("sp_GetColumns", _connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("p_table_name", OracleDbType.Varchar2).Value = actualTableName;
                var cursorParam = cmd.Parameters.Add("p_cursor", OracleDbType.RefCursor);
                cursorParam.Direction = ParameterDirection.Output;

                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    columns.Add(new TableColumn
                    {
                        Name = reader.GetString(0),
                        DataType = reader.GetString(1),
                        Nullable = reader.GetString(2) == "Y"
                    });
                }
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to get columns for table '{tableName}': {ex.Message}", ex);
            }

            return columns;
        }

        public async Task<List<Privilege>> GetExistingUserPrivilegesAsync(string username)
        {
            if (_connection == null || _connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Connection not initialized or closed. Call InitializeConnection first.");

            var privileges = new List<Privilege>();

            try
            {
                using var cmd = new OracleCommand("sp_GetExistingPrivs", _connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("p_grantee", OracleDbType.Varchar2).Value = username;
                var cursorParam = cmd.Parameters.Add("p_cursor", OracleDbType.RefCursor);
                cursorParam.Direction = ParameterDirection.Output;

                using var reader = await cmd.ExecuteReaderAsync();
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
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to get existing privileges for user '{username}': {ex.Message}", ex);
            }

            return privileges;
        }
        
        
        //USER
        public async Task CreateUserAsync(string username, string password)
        {
            if (_connection == null || _connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Connection not initialized or closed.");

            try
            {
                using var cmd = new OracleCommand("sp_CreateUser", _connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("p_username", OracleDbType.Varchar2).Value = username;
                cmd.Parameters.Add("p_password", OracleDbType.Varchar2).Value = password;

                await cmd.ExecuteNonQueryAsync();
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException(
                    $"Failed to create user '{username}': {ex.Message}", ex);
            }
        }
        
        
        public async Task DropUserAsync(string username)
        {
            if (_connection == null || _connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Connection not initialized or closed.");

            try
            {
                using var cmd = new OracleCommand("sp_DropUser", _connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("p_username", OracleDbType.Varchar2).Value = username;

                await cmd.ExecuteNonQueryAsync();
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException(
                    $"Failed to drop user '{username}': {ex.Message}", ex);
            }
        }
        
        public async Task AlterUserAsync(string username, string password)
        {
            if (_connection == null || _connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Connection not initialized or closed.");

            try
            {
                using var cmd = new OracleCommand("sp_AlterUser", _connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("p_username", OracleDbType.Varchar2).Value = username;
                cmd.Parameters.Add("p_password", OracleDbType.Varchar2).Value = password;

                await cmd.ExecuteNonQueryAsync();
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException(
                    $"Failed to alter user '{username}': {ex.Message}", ex);
            }
        }
        
        public async Task<List<User>> GetUsersAsync()
        {
            if (_connection == null || _connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Connection not initialized or closed.");

            var users = new List<User>();

            try
            {
                using var cmd = new OracleCommand("sp_GetUsers", _connection);
                cmd.CommandType = CommandType.StoredProcedure;

                var cursorParam = cmd.Parameters.Add("p_cursor", OracleDbType.RefCursor);
                cursorParam.Direction = ParameterDirection.Output;

                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    users.Add(new User
                    {
                        Username = reader.GetString(0),
                        CreatedAt = reader.IsDBNull(1) ? DateTime.MinValue : reader.GetDateTime(1),
                        DefaultTablespace = reader.IsDBNull(2) ? "" : reader.GetString(2),
                        Profile = reader.IsDBNull(3) ? "" : reader.GetString(3),
                        Status = reader.IsDBNull(4) ? 0 :  MapStatus(reader.GetString(4))
                    });
                }
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException(
                    $"Failed to get users: {ex.Message}", ex);
            }

            return users;
        }

        private int MapStatus(string status)
        {
            return status.ToUpper() switch
            {
                "OPEN" => 0,
                "LOCKER" => 1,
                "EXPIRED" => 2,
                "LOCKER & EXPIRED" => 3,
                _ => 0
            };
        }
        
        public async Task GrantToUserAsync(string username, string privilege, bool withGrantOption)
        {
            if (_connection == null || _connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Connection not initialized or closed.");

            try
            {
                using var cmd = new OracleCommand("sp_GrantToUser", _connection);
                cmd.CommandType = CommandType.StoredProcedure;

                // 1. Tên User nhận quyền
                cmd.Parameters.Add("p_username", OracleDbType.Varchar2).Value = username;
        
                // 2. Chuỗi quyền (Ví dụ: "SELECT ON HR.EMPLOYEES")
                cmd.Parameters.Add("p_privilege", OracleDbType.Varchar2).Value = privilege;
        
                // 3. Tùy chọn cấp tiếp (1: True, 0: False)
                cmd.Parameters.Add("p_with_option", OracleDbType.Int32).Value = withGrantOption ? 1 : 0;

                await cmd.ExecuteNonQueryAsync();
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException(
                    $"Failed to grant privilege '{privilege}' to user '{username}': {ex.Message}", ex);
            }
        }
    }
}