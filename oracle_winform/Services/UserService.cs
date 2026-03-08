using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using oracle_winform.Models;
using oracle_winform.Types;
using System.Data;

namespace oracle_winform.Services
{
    public class UserService : IUserService
    {
        private readonly IOracleService _oracleService;

        public UserService(IOracleService oracleService)
        {
            _oracleService = oracleService;
            System.Diagnostics.Debug.WriteLine("[UserService] Instance created");
        }

        public async Task<(List<User> Users, PaginationInfo Pagination)> GetUsersAsync(
            string? search = null,
            string? roleName = null,
            int page = 1,
            int pageSize = 20)
        {
            System.Diagnostics.Debug.WriteLine("==========================================");
            System.Diagnostics.Debug.WriteLine($"[UserService] GetUsersAsync called - Search: '{search}', Role: '{roleName}', Page: {page}, Size: {pageSize}");
            
            var connection = _oracleService.GetConnection();
            
            if (connection == null || connection.State != ConnectionState.Open)
            {
                System.Diagnostics.Debug.WriteLine("[UserService] ERROR: Database connection is not open!");
                throw new InvalidOperationException("Database connection is not open");
            }

            var users = new List<User>();
            var pagination = new PaginationInfo { CurrentPage = page, PageSize = pageSize };

            try
            {
                using var cmd = new OracleCommand("PKG_USER_ROLE_MGMT.sp_GetUsers", connection);
                cmd.CommandType = CommandType.StoredProcedure;

                var cursorParam = cmd.Parameters.Add("p_cursor", OracleDbType.RefCursor);
                cursorParam.Direction = ParameterDirection.Output;
                
                cmd.Parameters.Add("p_search", OracleDbType.Varchar2).Value = (object?)search ?? DBNull.Value;
                cmd.Parameters.Add("p_role_name", OracleDbType.Varchar2).Value = (object?)roleName ?? DBNull.Value;
                cmd.Parameters.Add("p_page", OracleDbType.Int32).Value = page;
                cmd.Parameters.Add("p_size", OracleDbType.Int32).Value = pageSize;

                System.Diagnostics.Debug.WriteLine("[UserService] Executing PKG_USER_ROLE_MGMT.sp_GetUsers...");
                await cmd.ExecuteNonQueryAsync();
                System.Diagnostics.Debug.WriteLine("[UserService] Procedure executed successfully");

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
                        System.Diagnostics.Debug.WriteLine($"[UserService] Total Count from DB: {totalCount}");
                    }

                    var user = new User
                    {
                        Username = reader.GetString(reader.GetOrdinal("username")),
                        CreatedAt = reader.IsDBNull(reader.GetOrdinal("created")) ? DateTime.MinValue : reader.GetDateTime(reader.GetOrdinal("created")),
                        DefaultTablespace = reader.IsDBNull(reader.GetOrdinal("default_tablespace")) ? "" : reader.GetString(reader.GetOrdinal("default_tablespace")),
                        TemporaryTablespace = reader.IsDBNull(reader.GetOrdinal("temporary_tablespace")) ? "" : reader.GetString(reader.GetOrdinal("temporary_tablespace")),
                        Profile = reader.IsDBNull(reader.GetOrdinal("profile")) ? "" : reader.GetString(reader.GetOrdinal("profile")),
                        Status = reader.IsDBNull(reader.GetOrdinal("account_status")) ? 0 : MapStatus(reader.GetString(reader.GetOrdinal("account_status")))
                    };
                    
                    users.Add(user);
                    System.Diagnostics.Debug.WriteLine($"[UserService]   Row {rowCount}: {user.Username} - Status: {user.Status}");
                }

                pagination.TotalItems = totalCount;
                
                System.Diagnostics.Debug.WriteLine($"[UserService] Fetched {users.Count} users");
                System.Diagnostics.Debug.WriteLine($"[UserService] Pagination - Current: {pagination.CurrentPage}, Total Pages: {pagination.TotalPages}, Total Items: {pagination.TotalItems}");
                System.Diagnostics.Debug.WriteLine("==========================================");
            }
            catch (OracleException ex)
            {
                System.Diagnostics.Debug.WriteLine($"[UserService] Oracle Error: {ex.Message}");
                throw new InvalidOperationException($"Failed to get users: {ex.Message}", ex);
            }

            return (users, pagination);
        }

        public async Task CreateUserAsync(string username, string password, string? defaultTablespace = null, string? temporaryTablespace = null)
        {
            System.Diagnostics.Debug.WriteLine($"[UserService] CreateUserAsync called - Username: {username}");
            System.Diagnostics.Debug.WriteLine($"[UserService]   DefaultTablespace: {defaultTablespace ?? "null"}");
            System.Diagnostics.Debug.WriteLine($"[UserService]   TemporaryTablespace: {temporaryTablespace ?? "null"}");

            var connection = _oracleService.GetConnection();

            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            try
            {
                using var cmd = new OracleCommand("PKG_USER_ROLE_MGMT.sp_CreateUser", connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("p_username", OracleDbType.Varchar2).Value = username;
                cmd.Parameters.Add("p_password", OracleDbType.Varchar2).Value = password;
                cmd.Parameters.Add("p_default_tablespace", OracleDbType.Varchar2).Value = (object?)defaultTablespace ?? DBNull.Value;
                cmd.Parameters.Add("p_temporary_tablespace", OracleDbType.Varchar2).Value = (object?)temporaryTablespace ?? DBNull.Value;

                var statusParam = cmd.Parameters.Add("p_status", OracleDbType.Varchar2, 100);
                statusParam.Direction = ParameterDirection.Output;

                var messageParam = cmd.Parameters.Add("p_message", OracleDbType.Varchar2, 4000);
                messageParam.Direction = ParameterDirection.Output;

                System.Diagnostics.Debug.WriteLine($"[UserService] Executing PKG_USER_ROLE_MGMT.sp_CreateUser for '{username}'...");
                await cmd.ExecuteNonQueryAsync();

                var status = statusParam.Value?.ToString();
                var message = messageParam.Value?.ToString();

                System.Diagnostics.Debug.WriteLine($"[UserService] Result: {status} - {message}");

                if (status != "SUCCESS")
                {
                    throw new InvalidOperationException(message ??"Failed to create user");
                }

                System.Diagnostics.Debug.WriteLine($"[UserService] ✅ User '{username}' created successfully");
            }
            catch (OracleException ex)
            {
                System.Diagnostics.Debug.WriteLine($"[UserService] ❌ Failed to create user: {ex.Message}");
                throw new InvalidOperationException($"Failed to create user '{username}': {ex.Message}", ex);
            }
        }

        public async Task UpdateUserAsync(string username, string? password = null, string? defaultTablespace = null, string? temporaryTablespace = null)
        {
            System.Diagnostics.Debug.WriteLine($"[UserService] UpdateUserAsync called - Username: {username}");
            System.Diagnostics.Debug.WriteLine($"[UserService]   Password: {(password != null ? "***" : "null")}");
            System.Diagnostics.Debug.WriteLine($"[UserService]   DefaultTablespace: {defaultTablespace ?? "null"}");
            System.Diagnostics.Debug.WriteLine($"[UserService]   TemporaryTablespace: {temporaryTablespace ?? "null"}");

            var connection = _oracleService.GetConnection();

            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            try
            {
                using var cmd = new OracleCommand("PKG_USER_ROLE_MGMT.sp_AlterUser", connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("p_username", OracleDbType.Varchar2).Value = username;
                cmd.Parameters.Add("p_password", OracleDbType.Varchar2).Value = (object?)password ?? DBNull.Value;
                cmd.Parameters.Add("p_default_tablespace", OracleDbType.Varchar2).Value = (object?)defaultTablespace ?? DBNull.Value;
                cmd.Parameters.Add("p_temporary_tablespace", OracleDbType.Varchar2).Value = (object?)temporaryTablespace ?? DBNull.Value;

                var statusParam = cmd.Parameters.Add("p_status", OracleDbType.Varchar2, 100);
                statusParam.Direction = ParameterDirection.Output;

                var messageParam = cmd.Parameters.Add("p_message", OracleDbType.Varchar2, 4000);
                messageParam.Direction = ParameterDirection.Output;

                await cmd.ExecuteNonQueryAsync();

                var status = statusParam.Value?.ToString();
                var message = messageParam.Value?.ToString();

                if (status != "SUCCESS")
                {
                    throw new InvalidOperationException(message ??"Failed to update user");
                }

                System.Diagnostics.Debug.WriteLine($"[UserService] ✅ User '{username}' updated successfully");
            }
            catch (OracleException ex)
            {
                System.Diagnostics.Debug.WriteLine($"[UserService] ❌ Failed to update user: {ex.Message}");
                throw new InvalidOperationException($"Failed to update user '{username}': {ex.Message}", ex);
            }
        }

        public async Task DeleteUserAsync(string username)
        {
            System.Diagnostics.Debug.WriteLine($"[UserService] DeleteUserAsync called - Username: {username}");
            
            var connection = _oracleService.GetConnection();
            
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            try
            {
                using var cmd = new OracleCommand("PKG_USER_ROLE_MGMT.sp_DropUser", connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("p_username", OracleDbType.Varchar2).Value = username;
                
                var statusParam = cmd.Parameters.Add("p_status", OracleDbType.Varchar2, 100);
                statusParam.Direction = ParameterDirection.Output;
                
                var messageParam = cmd.Parameters.Add("p_message", OracleDbType.Varchar2, 4000);
                messageParam.Direction = ParameterDirection.Output;

                await cmd.ExecuteNonQueryAsync();

                var status = statusParam.Value?.ToString();
                var message = messageParam.Value?.ToString();

                if (status != "SUCCESS")
                {
                    throw new InvalidOperationException(message ??"Failed to delete user");
                }
                
                System.Diagnostics.Debug.WriteLine($"[UserService] ? User '{username}' deleted successfully");
            }
            catch (OracleException ex)
            {
                System.Diagnostics.Debug.WriteLine($"[UserService] ? Failed to delete user: {ex.Message}");
                throw new InvalidOperationException($"Failed to delete user '{username}': {ex.Message}", ex);
            }
        }

        public async Task GrantPrivilegeToUserAsync(string username, string privilege, bool withGrantOption)
        {
            System.Diagnostics.Debug.WriteLine($"[UserService] GrantPrivilegeToUserAsync - User: {username}, Privilege: {privilege}, WithGrant: {withGrantOption}");
            
            var connection = _oracleService.GetConnection();
            
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            try
            {
                using var cmd = new OracleCommand("PKG_USER_ROLE_MGMT.sp_GrantToUser", connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("p_username", OracleDbType.Varchar2).Value = username;
                cmd.Parameters.Add("p_privilege", OracleDbType.Varchar2).Value = privilege;
                cmd.Parameters.Add("p_with_option", OracleDbType.Int32).Value = withGrantOption ? 1 : 0;
                
                var statusParam = cmd.Parameters.Add("p_status", OracleDbType.Varchar2, 100);
                statusParam.Direction = ParameterDirection.Output;
                
                var messageParam = cmd.Parameters.Add("p_message", OracleDbType.Varchar2, 4000);
                messageParam.Direction = ParameterDirection.Output;

                await cmd.ExecuteNonQueryAsync();

                var status = statusParam.Value?.ToString();
                var message = messageParam.Value?.ToString();

                if (status != "SUCCESS")
                {
                    throw new InvalidOperationException(message ??"Failed to grant privilege");
                }
                
                System.Diagnostics.Debug.WriteLine($"[UserService] ? Privilege granted to '{username}'");
            }
            catch (OracleException ex)
            {
                System.Diagnostics.Debug.WriteLine($"[UserService] ? Failed to grant privilege: {ex.Message}");
                throw new InvalidOperationException($"Failed to grant privilege to '{username}': {ex.Message}", ex);
            }
        }

        private int MapStatus(string status)
        {
            return status.ToUpper() switch
            {
                "OPEN" => 0,
                "LOCKED" => 1,
                "EXPIRED" => 2,
                "LOCKED & EXPIRED" => 3,
                _ => 0
            };
        }
    }
}
