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

        public async Task CreateRoleAsync(string roleName)
        {
            if (_connection == null || _connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Connection not initialized or closed. Call InitializeConnection first.");

            try
            {
                using var cmd = new OracleCommand("sp_create_role", _connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("p_role_name", OracleDbType.Varchar2).Value = roleName;

                await cmd.ExecuteNonQueryAsync();
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to create role '{roleName}': {ex.Message}", ex);
            }
        }

        public async Task DropRoleAsync(string roleName)
        {
            if (_connection == null || _connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Connection not initialized or closed. Call InitializeConnection first.");

            try
            {
                using var cmd = new OracleCommand("sp_drop_role", _connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("p_role_name", OracleDbType.Varchar2).Value = roleName;

                await cmd.ExecuteNonQueryAsync();
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to drop role '{roleName}': {ex.Message}", ex);
            }
        }

        public async Task GrantRoleAsync(
            string parentRole,
            string childRole,
            bool withAdmin)
        {
            if (_connection == null || _connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Connection not initialized or closed. Call InitializeConnection first.");

            try
            {
                using var cmd = new OracleCommand("sp_grant_role", _connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("p_parent_role", OracleDbType.Varchar2).Value = parentRole;
                cmd.Parameters.Add("p_child_role", OracleDbType.Varchar2).Value = childRole;
                cmd.Parameters.Add("p_with_admin", OracleDbType.Int32).Value = withAdmin ? 1 : 0;

                await cmd.ExecuteNonQueryAsync();
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to grant role '{childRole}' to '{parentRole}': {ex.Message}", ex);
            }
        }

        public async Task RevokeRoleAsync(
            string parentRole,
            string childRole)
        {
            if (_connection == null || _connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Connection not initialized or closed. Call InitializeConnection first.");

            try
            {
                using var cmd = new OracleCommand("sp_revoke_role", _connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("p_parent_role", OracleDbType.Varchar2).Value = parentRole;
                cmd.Parameters.Add("p_child_role", OracleDbType.Varchar2).Value = childRole;

                await cmd.ExecuteNonQueryAsync();
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to revoke role '{childRole}' from '{parentRole}': {ex.Message}", ex);
            }
        }

        public async Task GrantPrivilegeAsync(
            string roleName,
            Privilege privilege)
        {
            if (_connection == null || _connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Connection not initialized or closed. Call InitializeConnection first.");

            try
            {
                using var cmd = new OracleCommand("sp_grant_privilege", _connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("p_role_name", OracleDbType.Varchar2).Value = roleName;
                cmd.Parameters.Add("p_privilege", OracleDbType.Varchar2).Value = privilege.PrivilegeSql;
                cmd.Parameters.Add("p_with_admin", OracleDbType.Int32).Value = privilege.WithGrantOption ? 1 : 0;

                await cmd.ExecuteNonQueryAsync();
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to grant privilege '{privilege.PrivilegeSql}' to role '{roleName}': {ex.Message}", ex);
            }
        }

        public async Task RevokePrivilegeAsync(
            string roleName,
            Privilege privilege)
        {
            if (_connection == null || _connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Connection not initialized or closed. Call InitializeConnection first.");

            try
            {
                using var cmd = new OracleCommand("sp_revoke_privilege", _connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("p_role_name", OracleDbType.Varchar2).Value = roleName;
                cmd.Parameters.Add("p_privilege", OracleDbType.Varchar2).Value = privilege.PrivilegeSql;

                await cmd.ExecuteNonQueryAsync();
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to revoke privilege '{privilege.PrivilegeSql}' from role '{roleName}': {ex.Message}", ex);
            }
        }

        public async Task<List<Role>> GetAllRolesAsync()
        {
            if (_connection == null || _connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Connection not initialized or closed. Call InitializeConnection first.");

            var roles = new List<Role>();

            try
            {
                using var cmd = new OracleCommand("sp_list_roles", _connection);
                cmd.CommandType = CommandType.StoredProcedure;

                var cursorParam = cmd.Parameters.Add("p_cursor", OracleDbType.RefCursor);
                cursorParam.Direction = ParameterDirection.Output;

                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    roles.Add(new Role
                    {
                        Name = reader.GetString(0),
                        GrantedUsers = reader.IsDBNull(5) ? 0 : reader.GetInt32(5),
                        Created = DateTime.Now
                    });
                }
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to get all roles: {ex.Message}", ex);
            }

            return roles;
        }

        public async Task<List<Role>> GetRoleHierarchyAsync(string roleName)
        {
            if (_connection == null || _connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Connection not initialized or closed. Call InitializeConnection first.");

            var childRoles = new List<Role>();

            try
            {
                using var cmd = new OracleCommand("sp_get_role_hierarchy", _connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("p_role_name", OracleDbType.Varchar2).Value = roleName;
                var cursorParam = cmd.Parameters.Add("p_cursor", OracleDbType.RefCursor);
                cursorParam.Direction = ParameterDirection.Output;

                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    childRoles.Add(new Role
                    {
                        Name = reader.GetString(0),
                        // TODO: Map from dba_roles.CREATED column if available in future
                        Created = DateTime.Now
                    });
                }
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to get role hierarchy for '{roleName}': {ex.Message}", ex);
            }

            return childRoles;
        }

        public async Task<List<Privilege>> GetRolePrivilegesAsync(string roleName)
        {
            if (_connection == null || _connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Connection not initialized or closed. Call InitializeConnection first.");

            var privileges = new List<Privilege>();

            try
            {
                using var cmd = new OracleCommand("sp_get_role_privileges", _connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("p_role_name", OracleDbType.Varchar2).Value = roleName;
                var cursorParam = cmd.Parameters.Add("p_cursor", OracleDbType.RefCursor);
                cursorParam.Direction = ParameterDirection.Output;

                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var privilege = reader.GetString(0);
                    var tableName = reader.IsDBNull(1) ? null : reader.GetString(1);
                    var owner = reader.IsDBNull(3) ? null : reader.GetString(3);
                    var grantable = reader.GetString(4);

                    string privilegeSql;
                    if (!string.IsNullOrEmpty(tableName) && !string.IsNullOrEmpty(owner))
                    {
                        privilegeSql = $"{privilege} ON {owner}.{tableName}";
                    }
                    else
                    {
                        privilegeSql = privilege;
                    }

                    privileges.Add(new Privilege
                    {
                        PrivilegeSql = privilegeSql,
                        WithGrantOption = grantable == "YES"
                    });
                }
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to get privileges for role '{roleName}': {ex.Message}", ex);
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