using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using oracle_winform.Types;
using System.Data;

namespace oracle_winform.Services
{
    public class PrivilegeService : IPrivilegeService
    {
        private readonly IOracleService _oracleService;

        public PrivilegeService(IOracleService oracleService)
        {
            _oracleService = oracleService;
            System.Diagnostics.Debug.WriteLine("[PrivilegeService] Instance created");
        }

        public async Task GrantObjectPrivilegeAsync(string grantee, string objectName, string privilege, bool withGrant)
        {
            System.Diagnostics.Debug.WriteLine($"[PrivilegeService] GrantObjectPrivilegeAsync - Grantee: {grantee}, Object: {objectName}, Privilege: {privilege}");
            
            var connection = _oracleService.GetConnection();
            
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            try
            {
                using var cmd = new OracleCommand("SYS.PKG_USER_ROLE_MGMT.sp_GrantObjectPriv", connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("p_grantee", OracleDbType.Varchar2).Value = grantee;
                cmd.Parameters.Add("p_objname", OracleDbType.Varchar2).Value = objectName;
                cmd.Parameters.Add("p_priv", OracleDbType.Varchar2).Value = privilege;
                cmd.Parameters.Add("p_with_grant", OracleDbType.Int32).Value = withGrant ? 1 : 0;

                await cmd.ExecuteNonQueryAsync();
                
                System.Diagnostics.Debug.WriteLine($"[PrivilegeService] ? Object privilege granted");
            }
            catch (OracleException ex)
            {
                System.Diagnostics.Debug.WriteLine($"[PrivilegeService] ? Failed: {ex.Message}");
                throw new InvalidOperationException($"Failed to grant object privilege: {ex.Message}", ex);
            }
        }

        public async Task GrantColumnPrivilegeAsync(string grantee, string tableName, string columnName, string privilege, bool withGrant)
        {
            System.Diagnostics.Debug.WriteLine($"[PrivilegeService] GrantColumnPrivilegeAsync - Grantee: {grantee}, Table: {tableName}, Column: {columnName}");
            
            var connection = _oracleService.GetConnection();
            
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            try
            {
                using var cmd = new OracleCommand("SYS.PKG_USER_ROLE_MGMT.sp_GrantColumnPriv", connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("p_grantee", OracleDbType.Varchar2).Value = grantee;
                cmd.Parameters.Add("p_table", OracleDbType.Varchar2).Value = tableName;
                cmd.Parameters.Add("p_column", OracleDbType.Varchar2).Value = columnName;
                cmd.Parameters.Add("p_priv", OracleDbType.Varchar2).Value = privilege;
                cmd.Parameters.Add("p_with_grant", OracleDbType.Int32).Value = withGrant ? 1 : 0;
                await cmd.ExecuteNonQueryAsync();
                
                System.Diagnostics.Debug.WriteLine($"[PrivilegeService] ? Column privilege granted");
            }
            catch (OracleException ex)
            {
                System.Diagnostics.Debug.WriteLine($"[PrivilegeService] ? Failed: {ex.Message}");
                throw new InvalidOperationException($"Failed to grant column privilege: {ex.Message}", ex);
            }
        }

        public async Task RevokeObjectPrivilegeAsync(string grantee, string objectName, string privilege)
        {
            System.Diagnostics.Debug.WriteLine($"[PrivilegeService] RevokeObjectPrivilegeAsync - Grantee: {grantee}, Object: {objectName}");
            
            var connection = _oracleService.GetConnection();
            
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            try
            {
                using var cmd = new OracleCommand("SYS.PKG_USER_ROLE_MGMT.sp_RevokeObjectPriv", connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("p_grantee", OracleDbType.Varchar2).Value = grantee;
                cmd.Parameters.Add("p_objname", OracleDbType.Varchar2).Value = objectName;
                cmd.Parameters.Add("p_priv", OracleDbType.Varchar2).Value = privilege;

                await cmd.ExecuteNonQueryAsync();
                
                System.Diagnostics.Debug.WriteLine($"[PrivilegeService] ? Privilege revoked");
            }
            catch (OracleException ex)
            {
                System.Diagnostics.Debug.WriteLine($"[PrivilegeService] ? Failed: {ex.Message}");
                throw new InvalidOperationException($"Failed to revoke privilege: {ex.Message}", ex);
            }
        }

        public async Task GrantRoleToUserAsync(string username, string roleName, bool withAdmin)
        {
            System.Diagnostics.Debug.WriteLine($"[PrivilegeService] GrantRoleToUserAsync - User: {username}, Role: {roleName}, WithAdmin: {withAdmin}");
            
            var connection = _oracleService.GetConnection();
            
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            try
            {
                using var cmd = new OracleCommand("SYS.PKG_USER_ROLE_MGMT.sp_GrantRole", connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("p_grantee", OracleDbType.Varchar2).Value = username;
                cmd.Parameters.Add("p_role_name", OracleDbType.Varchar2).Value = roleName;
                cmd.Parameters.Add("p_with_admin", OracleDbType.Int32).Value = withAdmin ? 1 : 0;

                await cmd.ExecuteNonQueryAsync();
                
                System.Diagnostics.Debug.WriteLine($"[PrivilegeService] ? Role granted to user");
            }
            catch (OracleException ex)
            {
                System.Diagnostics.Debug.WriteLine($"[PrivilegeService] ? Failed: {ex.Message}");
                throw new InvalidOperationException($"Failed to grant role to user: {ex.Message}", ex);
            }
        }

        public async Task RevokeRoleFromUserAsync(string username, string roleName)
        {
            System.Diagnostics.Debug.WriteLine($"[PrivilegeService] RevokeRoleFromUserAsync - User: {username}, Role: {roleName}");
            
            var connection = _oracleService.GetConnection();
            
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            try
            {
                using var cmd = new OracleCommand("SYS.PKG_USER_ROLE_MGMT.sp_RevokeRole", connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("p_grantee", OracleDbType.Varchar2).Value = username;
                cmd.Parameters.Add("p_role_name", OracleDbType.Varchar2).Value = roleName;

                await cmd.ExecuteNonQueryAsync();
                
                System.Diagnostics.Debug.WriteLine($"[PrivilegeService] ? Role revoked from user");
            }
            catch (OracleException ex)
            {
                System.Diagnostics.Debug.WriteLine($"[PrivilegeService] ? Failed: {ex.Message}");
                throw new InvalidOperationException($"Failed to revoke role from user: {ex.Message}", ex);
            }
        }

        public async Task GrantSystemPrivilegeAsync(string username, string privilegeName, bool withAdmin)
        {
            System.Diagnostics.Debug.WriteLine($"[PrivilegeService] GrantSystemPrivilegeAsync - User: {username}, Privilege: {privilegeName}");
            
            var connection = _oracleService.GetConnection();
            
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            try
            {
                using var cmd = new OracleCommand("SYS.PKG_USER_ROLE_MGMT.sp_GrantSystemPriv", connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("p_grantee", OracleDbType.Varchar2).Value = username;
                cmd.Parameters.Add("p_priv_name", OracleDbType.Varchar2).Value = privilegeName;
                cmd.Parameters.Add("p_with_admin", OracleDbType.Int32).Value = withAdmin ? 1 : 0;

                await cmd.ExecuteNonQueryAsync();
                
                System.Diagnostics.Debug.WriteLine($"[PrivilegeService] ? System privilege granted");
            }
            catch (OracleException ex)
            {
                System.Diagnostics.Debug.WriteLine($"[PrivilegeService] ? Failed: {ex.Message}");
                throw new InvalidOperationException($"Failed to grant system privilege: {ex.Message}", ex);
            }
        }

        public async Task RevokeSystemPrivilegeAsync(string username, string privilegeName)
        {
            System.Diagnostics.Debug.WriteLine($"[PrivilegeService] RevokeSystemPrivilegeAsync - User: {username}, Privilege: {privilegeName}");
            
            var connection = _oracleService.GetConnection();
            
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            try
            {
                using var cmd = new OracleCommand("SYS.PKG_USER_ROLE_MGMT.sp_RevokeSystemPriv", connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("p_grantee", OracleDbType.Varchar2).Value = username;
                cmd.Parameters.Add("p_priv_name", OracleDbType.Varchar2).Value = privilegeName;

                await cmd.ExecuteNonQueryAsync();
                
                System.Diagnostics.Debug.WriteLine($"[PrivilegeService] ? System privilege revoked");
            }
            catch (OracleException ex)
            {
                System.Diagnostics.Debug.WriteLine($"[PrivilegeService] ? Failed: {ex.Message}");
                throw new InvalidOperationException($"Failed to revoke system privilege: {ex.Message}", ex);
            }
        }

        public async Task<List<Models.SystemPrivilege>> GetUserSystemPrivilegesAsync(string username)
        {
            System.Diagnostics.Debug.WriteLine($"[PrivilegeService] GetUserSystemPrivilegesAsync - User: {username}");

            var connection = _oracleService.GetConnection();

            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            var privileges = new List<Models.SystemPrivilege>();

            try
            {
                using var cmd = new OracleCommand("SYS.PKG_USER_ROLE_MGMT.sp_GetUserSysPrivs", connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("p_grantee", OracleDbType.Varchar2).Value = username;

                var cursorParam = cmd.Parameters.Add("p_cursor", OracleDbType.RefCursor);
                cursorParam.Direction = ParameterDirection.Output;

                await cmd.ExecuteNonQueryAsync();

                using var reader = ((OracleRefCursor)cursorParam.Value).GetDataReader();

                while (await reader.ReadAsync())
                {
                    privileges.Add(new Models.SystemPrivilege
                    {
                        Privilege = reader.GetString(0),
                        AdminOption = reader.GetString(1)
                    });
                }

                System.Diagnostics.Debug.WriteLine($"[PrivilegeService] Found {privileges.Count} system privileges for {username}");
                return privileges;
            }
            catch (OracleException ex)
            {
                System.Diagnostics.Debug.WriteLine($"[PrivilegeService] Failed: {ex.Message}");
                throw new InvalidOperationException($"Failed to get system privileges: {ex.Message}", ex);
            }
        }

        public async Task<(List<string> Privileges, PaginationInfo Pagination)> GetAllSystemPrivilegesAsync(int page = 1, int pageSize = 50)
        {
            System.Diagnostics.Debug.WriteLine($"[PrivilegeService] GetAllSystemPrivilegesAsync - Page: {page}, Size: {pageSize}");

            var connection = _oracleService.GetConnection();

            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            var privileges = new List<string>();
            var pagination = new PaginationInfo { CurrentPage = page, PageSize = pageSize };

            try
            {
                using var cmd = new OracleCommand("SYS.PKG_USER_ROLE_MGMT.sp_GetAllSysPrivs", connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("p_page", OracleDbType.Int32).Value = page;
                cmd.Parameters.Add("p_size", OracleDbType.Int32).Value = pageSize;

                var cursorParam = cmd.Parameters.Add("p_cursor", OracleDbType.RefCursor);
                cursorParam.Direction = ParameterDirection.Output;

                await cmd.ExecuteNonQueryAsync();

                using var reader = ((OracleRefCursor)cursorParam.Value).GetDataReader();

                int totalCount = 0;
                while (await reader.ReadAsync())
                {
                    privileges.Add(reader.GetString(reader.GetOrdinal("name")));
                    if (totalCount == 0 && !reader.IsDBNull(reader.GetOrdinal("total_count")))
                    {
                        totalCount = reader.GetInt32(reader.GetOrdinal("total_count"));
                    }
                }

                pagination.TotalItems = totalCount;

                System.Diagnostics.Debug.WriteLine($"[PrivilegeService] Found {privileges.Count} system privileges on page {page}");
                return (privileges, pagination);
            }
            catch (OracleException ex)
            {
                System.Diagnostics.Debug.WriteLine($"[PrivilegeService] Failed: {ex.Message}");
                throw new InvalidOperationException($"Failed to get all system privileges: {ex.Message}", ex);
            }
        }
    }
}
