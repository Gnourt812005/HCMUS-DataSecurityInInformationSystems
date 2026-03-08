using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using oracle_winform.Models;
using oracle_winform.Types;
using System.Data;
using System.Collections.ObjectModel;

namespace oracle_winform.Services
{
    public class RoleService : IRoleService
    {
        private readonly IOracleService _oracleService;

        public RoleService(IOracleService oracleService)
        {
            _oracleService = oracleService;
            System.Diagnostics.Debug.WriteLine("[RoleService] Instance created");
        }

        public async Task<(List<Role> Roles, PaginationInfo Pagination)> GetRolesAsync(
            string? search = null,
            int page = 1,
            int pageSize = 20)
        {
            System.Diagnostics.Debug.WriteLine("==========================================");
            System.Diagnostics.Debug.WriteLine($"[RoleService] GetRolesAsync called - Search: '{search}', Page: {page}, Size: {pageSize}");
            
            var connection = _oracleService.GetConnection();
            
            if (connection == null || connection.State != ConnectionState.Open)
            {
                System.Diagnostics.Debug.WriteLine("[RoleService] ERROR: Database connection is not open!");
                throw new InvalidOperationException("Database connection is not open");
            }

            var roles = new List<Role>();
            var pagination = new PaginationInfo { CurrentPage = page, PageSize = pageSize };

            try
            {
                using var cmd = new OracleCommand("PKG_USER_ROLE_MGMT.sp_GetRoles", connection);
                cmd.CommandType = CommandType.StoredProcedure;

                var cursorParam = cmd.Parameters.Add("p_cursor", OracleDbType.RefCursor);
                cursorParam.Direction = ParameterDirection.Output;
                
                cmd.Parameters.Add("p_search", OracleDbType.Varchar2).Value = (object?)search ??  DBNull.Value;
                cmd.Parameters.Add("p_page", OracleDbType.Int32).Value = page;
                cmd.Parameters.Add("p_size", OracleDbType.Int32).Value = pageSize;

                System.Diagnostics.Debug.WriteLine("[RoleService] Executing PKG_USER_ROLE_MGMT.sp_GetRoles...");
                await cmd.ExecuteNonQueryAsync();
                System.Diagnostics.Debug.WriteLine("[RoleService] Procedure executed successfully");

                using var reader = ((OracleRefCursor)cursorParam.Value).GetDataReader();
                
                int totalCount = 0;
                int rowCount = 0;
                
                while (await reader.ReadAsync())
                {
                    rowCount++;
                    
                    // Extract total_count from first row
                    if (totalCount == 0 && !reader.IsDBNull(reader.GetOrdinal("total_count")))
                    {
                        totalCount = reader.GetInt32(reader.GetOrdinal("total_count"));
                        System.Diagnostics.Debug.WriteLine($"[RoleService] Total Count from DB: {totalCount}");
                    }

                    var role = new Role
                    {
                        Name = reader.GetString(reader.GetOrdinal("role")),
                        GrantedUsers = reader.IsDBNull(reader.GetOrdinal("user_count")) ? 0 : reader.GetInt32(reader.GetOrdinal("user_count")),
                        Created = reader.IsDBNull(reader.GetOrdinal("created")) ? DateTime.MinValue : reader.GetDateTime(reader.GetOrdinal("created")),
                        HasPassword = reader.IsDBNull(reader.GetOrdinal("has_password")) ? false : reader.GetInt32(reader.GetOrdinal("has_password")) == 1
                    };
                    
                    roles.Add(role);
                    System.Diagnostics.Debug.WriteLine($"[RoleService]   Row {rowCount}: {role.Name} - Users: {role.GrantedUsers}");
                }

                pagination.TotalItems = totalCount;
                
                System.Diagnostics.Debug.WriteLine($"[RoleService] Fetched {roles.Count} roles");
                System.Diagnostics.Debug.WriteLine($"[RoleService] Pagination - Current: {pagination.CurrentPage}, Total Pages: {pagination.TotalPages}, Total Items: {pagination.TotalItems}");
                System.Diagnostics.Debug.WriteLine("==========================================");
            }
            catch (OracleException ex)
            {
                System.Diagnostics.Debug.WriteLine($"[RoleService] Oracle Error: {ex.Message}");
                throw new InvalidOperationException($"Failed to get roles: {ex.Message}", ex);
            }

            return (roles, pagination);
        }

        public async Task<RoleInfo> GetRoleInfoAsync(string roleName)
        {
            System.Diagnostics.Debug.WriteLine($"[RoleService] GetRoleInfoAsync called - Role: {roleName}");
            
            var connection = _oracleService.GetConnection();
            
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            try
            {
                using var cmd = new OracleCommand("PKG_USER_ROLE_MGMT.sp_GetRoleInfo", connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("p_role_name", OracleDbType.Varchar2).Value = roleName;
                
                var infoParam = cmd.Parameters.Add("p_info", OracleDbType.RefCursor);
                infoParam.Direction = ParameterDirection.Output;
                
                var sysPrivsParam = cmd.Parameters.Add("p_sys_privs", OracleDbType.RefCursor);
                sysPrivsParam.Direction = ParameterDirection.Output;
                
                var objPrivsParam = cmd.Parameters.Add("p_obj_privs", OracleDbType.RefCursor);
                objPrivsParam.Direction = ParameterDirection.Output;

                await cmd.ExecuteNonQueryAsync();

                var roleInfo = new RoleInfo();

                // Read basic info
                using var infoReader = ((OracleRefCursor)infoParam.Value).GetDataReader();
                if (await infoReader.ReadAsync())
                {
                    roleInfo.Role = infoReader.GetString(infoReader.GetOrdinal("role"));
                    roleInfo.Created = infoReader.GetDateTime(infoReader.GetOrdinal("created"));
                    roleInfo.HasPassword = infoReader.GetInt32(infoReader.GetOrdinal("has_password")) == 1;
                    roleInfo.UserCount = infoReader.GetInt32(infoReader.GetOrdinal("user_count"));
                    roleInfo.SysPrivCount = infoReader.GetInt32(infoReader.GetOrdinal("sys_priv_count"));
                    roleInfo.ObjPrivCount = infoReader.GetInt32(infoReader.GetOrdinal("obj_priv_count"));
                }

                // Read system privileges
                using var sysPrivsReader = ((OracleRefCursor)sysPrivsParam.Value).GetDataReader();
                while (await sysPrivsReader.ReadAsync())
                {
                    roleInfo.SystemPrivileges.Add(new SystemPrivilege
                    {
                        Privilege = sysPrivsReader.GetString(sysPrivsReader.GetOrdinal("privilege")),
                        AdminOption = sysPrivsReader.GetString(sysPrivsReader.GetOrdinal("admin_option"))
                    });
                }

                // Read object privileges
                using var objPrivsReader = ((OracleRefCursor)objPrivsParam.Value).GetDataReader();
                while (await objPrivsReader.ReadAsync())
                {
                    roleInfo.ObjectPrivileges.Add(new ObjectPrivilege
                    {
                        Owner = objPrivsReader.GetString(objPrivsReader.GetOrdinal("owner")),
                        TableName = objPrivsReader.GetString(objPrivsReader.GetOrdinal("table_name")),
                        Privilege = objPrivsReader.GetString(objPrivsReader.GetOrdinal("privilege")),
                        Grantable = objPrivsReader.GetString(objPrivsReader.GetOrdinal("grantable"))
                    });
                }

                System.Diagnostics.Debug.WriteLine($"[RoleService] Role info retrieved: {roleInfo.Role}, SysPrivs: {roleInfo.SysPrivCount}, ObjPrivs: {roleInfo.ObjPrivCount}");
                return roleInfo;
            }
            catch (OracleException ex)
            {
                System.Diagnostics.Debug.WriteLine($"[RoleService] Failed to get role info: {ex.Message}");
                throw new InvalidOperationException($"Failed to get role info for '{roleName}': {ex.Message}", ex);
            }
        }

        public async Task CreateRoleAsync(string roleName, string? password = null)
        {
            System.Diagnostics.Debug.WriteLine($"[RoleService] CreateRoleAsync called - Role: {roleName}, HasPassword: {!string.IsNullOrEmpty(password)}");
            
            var connection = _oracleService.GetConnection();
            
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            try
            {
                using var cmd = new OracleCommand("PKG_USER_ROLE_MGMT.sp_CreateRole", connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("p_role_name", OracleDbType.Varchar2).Value = roleName;
                cmd.Parameters.Add("p_password", OracleDbType.Varchar2).Value = (object?)password ?? DBNull.Value;
                
                var statusParam = cmd.Parameters.Add("p_status", OracleDbType.Varchar2, 100);
                statusParam.Direction = ParameterDirection.Output;
                
                var messageParam = cmd.Parameters.Add("p_message", OracleDbType.Varchar2, 4000);
                messageParam.Direction = ParameterDirection.Output;

                await cmd.ExecuteNonQueryAsync();

                var status = statusParam.Value?.ToString();
                var message = messageParam.Value?.ToString();

                if (status != "SUCCESS")
                {
                    throw new InvalidOperationException(message ??"Failed to create role");
                }
                
                System.Diagnostics.Debug.WriteLine($"[RoleService] ? Role '{roleName}' created successfully");
            }
            catch (OracleException ex)
            {
                System.Diagnostics.Debug.WriteLine($"[RoleService] ? Failed to create role: {ex.Message}");
                throw new InvalidOperationException($"Failed to create role '{roleName}': {ex.Message}", ex);
            }
        }

        public async Task DeleteRoleAsync(string roleName)
        {
            System.Diagnostics.Debug.WriteLine($"[RoleService] DeleteRoleAsync called - Role: {roleName}");
            
            var connection = _oracleService.GetConnection();
            
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            try
            {
                using var cmd = new OracleCommand("PKG_USER_ROLE_MGMT.sp_DropRole", connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("p_role_name", OracleDbType.Varchar2).Value = roleName;
                
                var statusParam = cmd.Parameters.Add("p_status", OracleDbType.Varchar2, 100);
                statusParam.Direction = ParameterDirection.Output;
                
                var messageParam = cmd.Parameters.Add("p_message", OracleDbType.Varchar2, 4000);
                messageParam.Direction = ParameterDirection.Output;

                await cmd.ExecuteNonQueryAsync();

                var status = statusParam.Value?.ToString();
                var message = messageParam.Value?.ToString();

                if (status != "SUCCESS")
                {
                    throw new InvalidOperationException(message ??"Failed to delete role");
                }
                
                System.Diagnostics.Debug.WriteLine($"[RoleService] ? Role '{roleName}' deleted successfully");
            }
            catch (OracleException ex)
            {
                System.Diagnostics.Debug.WriteLine($"[RoleService] ? Failed to delete role: {ex.Message}");
                throw new InvalidOperationException($"Failed to delete role '{roleName}': {ex.Message}", ex);
            }
        }

        public async Task UpdateRolePasswordAsync(string roleName, string? password = null)
        {
            System.Diagnostics.Debug.WriteLine($"[RoleService] UpdateRolePasswordAsync called - Role: {roleName}, HasPassword: {!string.IsNullOrEmpty(password)}");

            var connection = _oracleService.GetConnection();

            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            try
            {
                using var cmd = new OracleCommand("PKG_USER_ROLE_MGMT.sp_UpdateRolePassword", connection);
                cmd.CommandType = CommandType.StoredProcedure;

                // Input parameters
                cmd.Parameters.Add("p_role_name", OracleDbType.Varchar2).Value = roleName;
                cmd.Parameters.Add("p_password", OracleDbType.Varchar2).Value = (object?)password ?? DBNull.Value;

                // Output parameters
                var statusParam = cmd.Parameters.Add("p_status", OracleDbType.Varchar2, 100);
                statusParam.Direction = ParameterDirection.Output;

                var messageParam = cmd.Parameters.Add("p_message", OracleDbType.Varchar2, 4000);
                messageParam.Direction = ParameterDirection.Output;

                // Execute procedure
                await cmd.ExecuteNonQueryAsync();

                // Check result
                var status = statusParam.Value?.ToString();
                var message = messageParam.Value?.ToString();

                if (status != "SUCCESS")
                {
                    throw new InvalidOperationException(message ?? "Failed to update role password");
                }

                if (!string.IsNullOrEmpty(password))
                {
                    System.Diagnostics.Debug.WriteLine($"[RoleService] Password set for role '{roleName}'");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"[RoleService] Password removed for role '{roleName}'");
                }
            }
            catch (OracleException ex)
            {
                System.Diagnostics.Debug.WriteLine($"[RoleService] Failed to update role password: {ex.Message}");
                throw new InvalidOperationException($"Failed to update password for role '{roleName}': {ex.Message}", ex);
            }
        }

        public async Task<(List<UserRole> Roles, PaginationInfo Pagination)> GetUserRolesAsync(
            string username,
            string? search = null,
            int page = 1,
            int pageSize = 20)
        {
            System.Diagnostics.Debug.WriteLine($"[RoleService] GetUserRolesAsync - Username: '{username}', Page: {page}");

            var connection = _oracleService.GetConnection();

            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            var roles = new List<UserRole>();
            var pagination = new PaginationInfo { CurrentPage = page, PageSize = pageSize };

            try
            {
                using var cmd = new OracleCommand("sp_GetUserRoles", connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("p_username", OracleDbType.Varchar2).Value = username;
                cmd.Parameters.Add("p_search", OracleDbType.Varchar2).Value = (object?)search ?? DBNull.Value;
                cmd.Parameters.Add("p_page", OracleDbType.Int32).Value = page;
                cmd.Parameters.Add("p_size", OracleDbType.Int32).Value = pageSize;

                var cursorParam = cmd.Parameters.Add("p_cursor", OracleDbType.RefCursor);
                cursorParam.Direction = ParameterDirection.Output;

                await cmd.ExecuteNonQueryAsync();

                using var reader = ((OracleRefCursor)cursorParam.Value).GetDataReader();

                int totalCount = 0;

                while (await reader.ReadAsync())
                {
                    if (totalCount == 0 && !reader.IsDBNull(reader.GetOrdinal("total_count")))
                    {
                        totalCount = reader.GetInt32(reader.GetOrdinal("total_count"));
                    }

                    roles.Add(new UserRole
                    {
                        RoleName = reader.GetString(reader.GetOrdinal("granted_role"))
                    });
                }

                pagination.TotalItems = totalCount;

                System.Diagnostics.Debug.WriteLine($"[RoleService] Fetched {roles.Count} roles for user '{username}'");
            }
            catch (OracleException ex)
            {
                System.Diagnostics.Debug.WriteLine($"[RoleService] Failed to get user roles: {ex.Message}");
                throw new InvalidOperationException($"Failed to get roles for user '{username}': {ex.Message}", ex);
            }

            return (roles, pagination);
        }

        public async Task SetRoleAsync(string roleName, string? password = null)
        {
            System.Diagnostics.Debug.WriteLine($"[RoleService] SetRoleAsync - Role: '{roleName}', HasPassword: {!string.IsNullOrEmpty(password)}");

            var connection = _oracleService.GetConnection();

            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            try
            {
                using var cmd = new OracleCommand("sp_SetRole", connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("p_role_name", OracleDbType.Varchar2).Value = roleName;
                cmd.Parameters.Add("p_password", OracleDbType.Varchar2).Value = (object?)password ?? DBNull.Value;

                var resultParam = cmd.Parameters.Add("p_result", OracleDbType.Int32);
                resultParam.Direction = ParameterDirection.Output;

                var messageParam = cmd.Parameters.Add("p_message", OracleDbType.Varchar2, 4000);
                messageParam.Direction = ParameterDirection.Output;

                await cmd.ExecuteNonQueryAsync();

                var result = Convert.ToInt32(resultParam.Value.ToString());
                var message = messageParam.Value.ToString();

                if (result != 1)
                {
                    throw new InvalidOperationException(message ?? "Failed to set role");
                }

                System.Diagnostics.Debug.WriteLine($"[RoleService] Role '{roleName}' activated successfully");
            }
            catch (OracleException ex)
            {
                System.Diagnostics.Debug.WriteLine($"[RoleService] Failed to set role: {ex.Message}");
                throw new InvalidOperationException($"Failed to set role '{roleName}': {ex.Message}", ex);
            }
        }
    }
}

