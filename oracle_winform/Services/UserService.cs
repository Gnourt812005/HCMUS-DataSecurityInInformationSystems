using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using oracle_winform.Models;
using oracle_winform.Models.Employee;
using oracle_winform.Types;
using System.Data;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using EmployeeListModel = oracle_winform.Models.Employee.EmployeeList;
using EmployeeModel = oracle_winform.Models.Employee.Employee;
using PatientListModel = oracle_winform.Models.Patient.PatientList;
using PatientModel = oracle_winform.Models.Patient.Patient;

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
                using var cmd = new OracleCommand("SYS.PKG_USER_ROLE_MGMT.sp_GetUsers", connection);
                cmd.CommandType = CommandType.StoredProcedure;

                var cursorParam = cmd.Parameters.Add("p_cursor", OracleDbType.RefCursor);
                cursorParam.Direction = ParameterDirection.Output;
                
                cmd.Parameters.Add("p_search", OracleDbType.Varchar2).Value = (object?)search ?? DBNull.Value;
                cmd.Parameters.Add("p_role_name", OracleDbType.Varchar2).Value = (object?)roleName ?? DBNull.Value;
                cmd.Parameters.Add("p_page", OracleDbType.Int32).Value = page;
                cmd.Parameters.Add("p_size", OracleDbType.Int32).Value = pageSize;

                System.Diagnostics.Debug.WriteLine("[UserService] Executing SYS.PKG_USER_ROLE_MGMT.sp_GetUsers...");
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
                using var cmd = new OracleCommand("SYS.PKG_USER_ROLE_MGMT.sp_CreateUser", connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("p_username", OracleDbType.Varchar2).Value = username;
                cmd.Parameters.Add("p_password", OracleDbType.Varchar2).Value = password;
                cmd.Parameters.Add("p_default_tablespace", OracleDbType.Varchar2).Value = (object?)defaultTablespace ?? DBNull.Value;
                cmd.Parameters.Add("p_temporary_tablespace", OracleDbType.Varchar2).Value = (object?)temporaryTablespace ?? DBNull.Value;

                System.Diagnostics.Debug.WriteLine($"[UserService] Executing SYS.PKG_USER_ROLE_MGMT.sp_CreateUser for '{username}'...");
                await cmd.ExecuteNonQueryAsync();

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
                using var cmd = new OracleCommand("SYS.PKG_USER_ROLE_MGMT.sp_AlterUser", connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("p_username", OracleDbType.Varchar2).Value = username;
                cmd.Parameters.Add("p_password", OracleDbType.Varchar2).Value = (object?)password ?? DBNull.Value;
                cmd.Parameters.Add("p_default_tablespace", OracleDbType.Varchar2).Value = (object?)defaultTablespace ?? DBNull.Value;
                cmd.Parameters.Add("p_temporary_tablespace", OracleDbType.Varchar2).Value = (object?)temporaryTablespace ?? DBNull.Value;

                await cmd.ExecuteNonQueryAsync();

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
                using var cmd = new OracleCommand("SYS.PKG_USER_ROLE_MGMT.sp_DropUser", connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("p_username", OracleDbType.Varchar2).Value = username;

                await cmd.ExecuteNonQueryAsync();
                
                System.Diagnostics.Debug.WriteLine($"[UserService] ✅ User '{username}' deleted successfully");
            }
            catch (OracleException ex)
            {
                System.Diagnostics.Debug.WriteLine($"[UserService] ? Failed to delete user: {ex.Message}");
                throw new InvalidOperationException($"Failed to delete user '{username}': {ex.Message}", ex);
            }
        }

        public async Task CreateHospitalUserAsync(string username, string password, int role)
        {
            if (role < 0 || role > 3)
            {
                throw new ArgumentOutOfRangeException("Invalid Role");
            }
            var connection = _oracleService.GetConnection();
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");
            try
            {
                using var cmd = new OracleCommand("ADMIN_HOSPITAL.PKG_USER_MANAGEMENT.sp_CreateNewUser", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.BindByName = true;
                cmd.Parameters.Add("p_identifier", OracleDbType.Varchar2).Value = username;
                cmd.Parameters.Add("p_password", OracleDbType.Varchar2).Value = password;
                cmd.Parameters.Add("p_role", OracleDbType.Int32).Value = role;
                await cmd.ExecuteNonQueryAsync();
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to create hospital user '{username}': {ex.Message}", ex);
            }
        }

        public async Task<PatientListModel> GetHospitalPatientAsync(string? search = null, int page = 1, int pageSize = 20)
        {
            var connection = _oracleService.GetConnection();

            if (connection == null || connection.State != ConnectionState.Open)
            {
                throw new InvalidOperationException("Database connection is not open");
            }

            var users = new List<PatientModel>();
            var pagination = new PaginationInfo { CurrentPage = page, PageSize = pageSize };

            try
            {
                using var cmd = new OracleCommand("ADMIN_HOSPITAL.PKG_USER_MANAGEMENT.sp_GetBenhNhanWithPagination", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.BindByName = true;

                var cursorParam = cmd.Parameters.Add("p_cursor", OracleDbType.RefCursor);
                cursorParam.Direction = ParameterDirection.Output;

                cmd.Parameters.Add("p_search", OracleDbType.Varchar2).Value = (object?)search ?? DBNull.Value;
                cmd.Parameters.Add("p_page", OracleDbType.Int32).Value = page;
                cmd.Parameters.Add("p_size", OracleDbType.Int32).Value = pageSize;

                await cmd.ExecuteNonQueryAsync();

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
                    }

                    var user = new PatientModel
                    {
                        MaBn = reader.GetInt32(reader.GetOrdinal("ma_bn")),
                        TenBn = reader.GetString(reader.GetOrdinal("ten_bn")),
                        Phai = MapGender(reader.GetInt32(reader.GetOrdinal("phai"))),
                        NgaySinh = reader.GetDateTime(reader.GetOrdinal("ngay_sinh")),
                        Cccd = reader.IsDBNull(reader.GetOrdinal("cccd")) ? "" : reader.GetString(reader.GetOrdinal("cccd"))
                    };

                    users.Add(user);
                }

                pagination.TotalItems = totalCount;

            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to get users: {ex.Message}", ex);
            }
            var result = new PatientListModel
            {
                Pagination = pagination,
                Items = users
            };
            return result;
        }

        public async Task<EmployeeListModel> GetHospitalEmployeeAsync(string? search = null, int page = 1, int pageSize = 20)
        {
            var connection = _oracleService.GetConnection();

            if (connection == null || connection.State != ConnectionState.Open)
            {
                throw new InvalidOperationException("Database connection is not open");
            }

            var users = new List<EmployeeModel>();
            var pagination = new PaginationInfo { CurrentPage = page, PageSize = pageSize };

            try
            {
                using var cmd = new OracleCommand("ADMIN_HOSPITAL.PKG_USER_MANAGEMENT.sp_GetNhanVienWithPagination", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.BindByName = true;

                var cursorParam = cmd.Parameters.Add("p_cursor", OracleDbType.RefCursor);
                cursorParam.Direction = ParameterDirection.Output;

                cmd.Parameters.Add("p_search", OracleDbType.Varchar2).Value = (object?)search ?? DBNull.Value;
                cmd.Parameters.Add("p_page", OracleDbType.Int32).Value = page;
                cmd.Parameters.Add("p_size", OracleDbType.Int32).Value = pageSize;
                cmd.Parameters.Add("p_role", OracleDbType.Int32).Value = DBNull.Value;

                await cmd.ExecuteNonQueryAsync();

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
                    }

                    var user = new EmployeeModel
                    {
                        MaNv = reader.GetInt32(reader.GetOrdinal("ma_nv")),
                        HoTen = reader.GetString(reader.GetOrdinal("ho_ten")),
                        Phai = MapGender(reader.GetInt32(reader.GetOrdinal("phai"))),
                        NgaySinh = reader.GetDateTime(reader.GetOrdinal("ngay_sinh")),
                        Cccd = reader.IsDBNull(reader.GetOrdinal("cccd")) ? "" : reader.GetString(reader.GetOrdinal("cccd")),
                        VaiTro = reader.IsDBNull(reader.GetOrdinal("vai_tro")) ? "" : MapEmployeeRole(reader.GetInt32(reader.GetOrdinal("vai_tro"))),
                        ChuyenKhoa = reader.IsDBNull(reader.GetOrdinal("chuyen_khoa")) ? "" : reader.GetString(reader.GetOrdinal("chuyen_khoa")),
                        QueQuan = reader.IsDBNull(reader.GetOrdinal("que_quan")) ? "" : reader.GetString(reader.GetOrdinal("que_quan")),
                        SoDt = reader.IsDBNull(reader.GetOrdinal("so_dt")) ? "" : reader.GetString(reader.GetOrdinal("so_dt")),
                        ChucVu = reader.IsDBNull(reader.GetOrdinal("chuc_vu")) ? "" : reader.GetString(reader.GetOrdinal("chuc_vu")),
                        MaKhoa = reader.IsDBNull(reader.GetOrdinal("ma_khoa")) ? "" : reader.GetString(reader.GetOrdinal("ma_khoa")),
                        MaChiNhanh = reader.IsDBNull(reader.GetOrdinal("chi_nhanh")) ? "" : reader.GetString(reader.GetOrdinal("chi_nhanh"))

                    };

                    users.Add(user);
                }

                pagination.TotalItems = totalCount;

            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to get users: {ex.Message}", ex);
            }
            var result = new EmployeeListModel
            {
                Pagination = pagination,
                Items = users
            };
            return result;
        }

        public async Task UpdateLabel(string username, ChucVu chucVu, MaKhoa maKhoa, ChiNhanh chiNhanh)
        {
            var connection = _oracleService.GetConnection();
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");
            try
            {
                using var cmd = new OracleCommand("ADMIN_HOSPITAL.PKG_USER_MANAGEMENT.sp_UpdateNhanVienHierarchy", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.BindByName = true;
                cmd.Parameters.Add("p_username", OracleDbType.Varchar2).Value = username;
                cmd.Parameters.Add("p_chuc_vu", OracleDbType.Varchar2).Value = chucVu.ToString();
                cmd.Parameters.Add("p_ma_khoa", OracleDbType.Varchar2).Value = maKhoa.ToString();
                cmd.Parameters.Add("p_chi_nhanh", OracleDbType.Varchar2).Value = chiNhanh.ToString();

                await cmd.ExecuteNonQueryAsync();
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to create hospital user '{username}': {ex.Message}", ex);
            }
        }

        private static string MapGender(int value)
        {
            return value switch
            {
                0 => "Nữ",
                1 => "Nam",
                _ => value.ToString()
            };
        }

        private static string MapEmployeeRole(int value)
        {
            return value switch
            {
                0 => "Điều phối viên",
                1 => "Bác sĩ",
                2 => "Kỹ thuật viên",
                _ => value.ToString()
            };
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
