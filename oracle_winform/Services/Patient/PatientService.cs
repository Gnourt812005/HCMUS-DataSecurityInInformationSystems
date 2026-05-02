using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using oracle_winform.Converters;
using PatientListModel = oracle_winform.Models.Patient.PatientList;
using PatientModel = oracle_winform.Models.Patient.Patient;
using oracle_winform.Types;
using System.Data;

namespace oracle_winform.Services.Patient
{
    public class PatientService : IPatientService
    {
        private readonly IOracleService _oracleService;

        public PatientService(IOracleService oracleService)
        {
            _oracleService = oracleService;
        }

        public async Task<PatientListModel> GetPatientsAsync(int page = 1, int pageSize = 20, string? search = null)
        {
            var connection = _oracleService.GetConnection(); 
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            var result = new PatientListModel
            {
                Pagination = new PaginationInfo { CurrentPage = page, PageSize = pageSize }
            };

            try
            {
                using var cmd = new OracleCommand("ADMIN_HOSPITAL.PKG_PATIENT_INFO.sp_GetBenhNhanWithPagination", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.Add("p_page_number", OracleDbType.Int32).Value = page;
                cmd.Parameters.Add("p_page_size", OracleDbType.Int32).Value = pageSize;
                cmd.Parameters.Add("p_search_text", OracleDbType.Varchar2).Value = (object?)search ?? DBNull.Value;

                var cursorParam = cmd.Parameters.Add("p_cursor", OracleDbType.RefCursor);
                cursorParam.Direction = ParameterDirection.Output;

                await cmd.ExecuteNonQueryAsync();

                using var reader = ((OracleRefCursor)cursorParam.Value).GetDataReader();
                int totalCount = 0;

                while (await reader.ReadAsync())
                {
                    if (totalCount == 0)
                    {
                        totalCount = reader.GetInt32Value("TOTAL_COUNT");
                    }

                    result.Items.Add(MapPatientListRow(reader));
                }

                result.Pagination.TotalItems = totalCount;
                return result;
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to get patients: {ex.Message}", ex);
            }
        }

        public async Task CreatePatientAsync(string identifier, string password, string? tenBn = null, int? phai = null, DateTime? ngaySinh = null, string? soNha = null, string? tenDuong = null, string? quanHuyen = null, string? tinhTp = null)
        {
            var connection = _oracleService.GetConnection();
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            try
            {
                using var cmd = new OracleCommand("ADMIN_HOSPITAL.PKG_PATIENT_REGISTRATION.sp_CreatePatientUser", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.Add("p_identifier", OracleDbType.Varchar2).Value = identifier;
                cmd.Parameters.Add("p_password", OracleDbType.Varchar2).Value = password;
                cmd.Parameters.Add("p_ten_bn", OracleDbType.NVarchar2).Value = (object?)tenBn ?? DBNull.Value;
                cmd.Parameters.Add("p_phai", OracleDbType.Int32).Value = (object?)phai ?? DBNull.Value;
                cmd.Parameters.Add("p_ngay_sinh", OracleDbType.Date).Value = (object?)ngaySinh ?? DBNull.Value;
                cmd.Parameters.Add("p_so_nha", OracleDbType.Varchar2).Value = (object?)soNha ?? DBNull.Value;
                cmd.Parameters.Add("p_ten_duong", OracleDbType.NVarchar2).Value = (object?)tenDuong ?? DBNull.Value;
                cmd.Parameters.Add("p_quan_huyen", OracleDbType.NVarchar2).Value = (object?)quanHuyen ?? DBNull.Value;
                cmd.Parameters.Add("p_tinh_tp", OracleDbType.NVarchar2).Value = (object?)tinhTp ?? DBNull.Value;

                await cmd.ExecuteNonQueryAsync();
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to create patient: {ex.Message}", ex);
            }
        }

        public async Task<PatientModel?> GetPatientByIdAsync(int maBn)
        {
            var connection = _oracleService.GetConnection();
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            try
            {
                // Assumed existing as requested by user
                using var cmd = new OracleCommand("ADMIN_HOSPITAL.PKG_PATIENT_INFO.sp_GetBenhNhanById", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.Add("p_ma_bn", OracleDbType.Int32).Value = maBn;

                var cursorParam = cmd.Parameters.Add("p_cursor", OracleDbType.RefCursor);
                cursorParam.Direction = ParameterDirection.Output;

                await cmd.ExecuteNonQueryAsync();

                using var reader = ((OracleRefCursor)cursorParam.Value).GetDataReader();
                if (await reader.ReadAsync())
                {
                    return MapPatient(reader);
                }

                return null;
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to get patient by id: {ex.Message}", ex);
            }
        }

        public async Task UpdatePatientInfoAsync(int maBn, string? tenBn = null, int? phai = null, DateTime? ngaySinh = null, string? cccd = null, string? soNha = null, string? tenDuong = null, string? quanHuyen = null, string? tinhTp = null, string? tienSuBenh = null, string? tienSuBenhGd = null, string? diUngThuoc = null)
        {
            var connection = _oracleService.GetConnection();
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            try
            {
                using var cmd = new OracleCommand("ADMIN_HOSPITAL.PKG_PATIENT_INFO.sp_UpdateBenhNhanInfo", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.Add("p_ma_bn", OracleDbType.Int32).Value = maBn;
                cmd.Parameters.Add("p_ten_bn", OracleDbType.NVarchar2).Value = (object?)tenBn ?? DBNull.Value;
                cmd.Parameters.Add("p_phai", OracleDbType.Int32).Value = (object?)phai ?? DBNull.Value;
                cmd.Parameters.Add("p_ngay_sinh", OracleDbType.Date).Value = (object?)ngaySinh ?? DBNull.Value;
                cmd.Parameters.Add("p_cccd", OracleDbType.Varchar2).Value = (object?)cccd ?? DBNull.Value;
                cmd.Parameters.Add("p_so_nha", OracleDbType.Varchar2).Value = (object?)soNha ?? DBNull.Value;
                cmd.Parameters.Add("p_ten_duong", OracleDbType.NVarchar2).Value = (object?)tenDuong ?? DBNull.Value;
                cmd.Parameters.Add("p_quan_huyen", OracleDbType.NVarchar2).Value = (object?)quanHuyen ?? DBNull.Value;
                cmd.Parameters.Add("p_tinh_tp", OracleDbType.NVarchar2).Value = (object?)tinhTp ?? DBNull.Value;
                cmd.Parameters.Add("p_tien_su_benh", OracleDbType.Clob).Value = (object?)tienSuBenh ?? DBNull.Value;
                cmd.Parameters.Add("p_tien_su_benh_gd", OracleDbType.Clob).Value = (object?)tienSuBenhGd ?? DBNull.Value;
                cmd.Parameters.Add("p_di_ung_thuoc", OracleDbType.Clob).Value = (object?)diUngThuoc ?? DBNull.Value;

                await cmd.ExecuteNonQueryAsync();
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to update patient: {ex.Message}", ex);
            }
        }

        public async Task DeletePatientAsync(int maBn, bool force = false)
        {
            var connection = _oracleService.GetConnection();
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            try
            {
                using var cmd = new OracleCommand("ADMIN_HOSPITAL.PKG_PATIENT_INFO.sp_DeleteBenhNhan", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.Add("p_ma_bn", OracleDbType.Int32).Value = maBn;
                cmd.Parameters.Add("p_force", OracleDbType.Int32).Value = force ? 1 : 0;

                await cmd.ExecuteNonQueryAsync();
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to delete patient: {ex.Message}", ex);
            }
        }

        private static PatientModel MapPatientListRow(IDataRecord record)
        {
            return new PatientModel
            {
                MaBn = record.GetInt32Value("MA_BN"),
                TenBn = record.GetStringValue("TEN_BN"),
                Phai = record.GetInt32Value("PHAI") == 1 ? "Nam" : "Nữ",
                NgaySinh = record.GetDateTimeValue("NGAY_SINH"),
                Cccd = record.GetStringValue("CCCD")
            };
        }

        private static PatientModel MapPatient(IDataRecord record)
        {
            return new PatientModel
            {
                MaBn = record.GetInt32Value("MA_BN"),
                TenBn = record.GetStringValue("TEN_BN"),
                Phai = record.GetInt32Value("PHAI") == 1 ? "Nam" : "Nữ",
                NgaySinh = record.GetDateTimeValue("NGAY_SINH"),
                Cccd = record.GetStringValue("CCCD"),
                SoNha = record.GetNullableStringValue("SO_NHA"),
                TenDuong = record.GetNullableStringValue("TEN_DUONG"),
                QuanHuyen = record.GetNullableStringValue("QUAN_HUYEN"),
                TinhTp = record.GetNullableStringValue("TINH_TP"),
                TienSuBenh = record.GetNullableStringValue("TIEN_SU_BENH"),
                TienSuBenhGd = record.GetNullableStringValue("TIEN_SU_BENH_GD"),
                DiUngThuoc = record.GetNullableStringValue("DI_UNG_THUOC")
            };
        }
    }
}
