using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using oracle_winform.Converters;
using EmployeeModel = oracle_winform.Models.Employee.Employee;
using System.Data;

namespace oracle_winform.Services.Employee
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IOracleService _oracleService;

        public EmployeeService(IOracleService oracleService)
        {
            _oracleService = oracleService;
        }

        public async Task<EmployeeModel?> GetEmployeeByIdAsync(int maNv)
        {
            var connection = _oracleService.GetConnection();
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            try
            {
                // Assumed existing as requested by user
                using var cmd = new OracleCommand("ADMIN_HOSPITAL.sp_GetNhanVienById", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.Add("p_ma_nv", OracleDbType.Int32).Value = maNv;

                var cursorParam = cmd.Parameters.Add("p_cursor", OracleDbType.RefCursor);
                cursorParam.Direction = ParameterDirection.Output;

                await cmd.ExecuteNonQueryAsync();

                using var reader = ((OracleRefCursor)cursorParam.Value).GetDataReader();
                if (await reader.ReadAsync())
                {
                    return MapEmployee(reader);
                }

                return null;
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to get employee by id: {ex.Message}", ex);
            }
        }

        public async Task UpdateEmployeeInfoAsync(int maNv, string? queQuan, string? soDt)
        {
            var connection = _oracleService.GetConnection();
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            try
            {
                using var cmd = new OracleCommand("ADMIN_HOSPITAL.sp_UpdateNhanVienInfo", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.Add("p_ma_nv", OracleDbType.Int32).Value = maNv;
                cmd.Parameters.Add("p_que_quan", OracleDbType.NVarchar2).Value = (object?)queQuan ?? DBNull.Value;
                cmd.Parameters.Add("p_so_dt", OracleDbType.Varchar2).Value = (object?)soDt ?? DBNull.Value;

                await cmd.ExecuteNonQueryAsync();
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to update employee info: {ex.Message}", ex);
            }
        }

        private static EmployeeModel MapEmployee(IDataRecord record)
        {
            return new EmployeeModel
            {
                MaNv = record.GetInt32Value("MA_NV"),
                HoTen = record.GetStringValue("HO_TEN"),
                Phai = record.GetStringValue("PHAI"),
                NgaySinh = record.GetDateTimeValue("NGAY_SINH"),
                Cccd = record.GetStringValue("CCCD"),
                QueQuan = record.GetNullableStringValue("QUE_QUAN"),
                SoDt = record.GetNullableStringValue("SO_DT"),
                VaiTro = record.GetNullableStringValue("VAI_TRO"),
                ChuyenKhoa = record.GetNullableStringValue("CHUYEN_KHOA")
            };
        }
    }
}
