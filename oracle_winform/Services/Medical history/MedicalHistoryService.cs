using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using oracle_winform.Converters;
using oracle_winform.Models.Medical_history;
using oracle_winform.Types;
using System.Data;
using MedicalHistoryListModel = oracle_winform.Models.Medical_history.MedicalHistoryList;
using MedicalHistoryModel = oracle_winform.Models.Medical_history.MedicalHistory;


namespace oracle_winform.Services.Medical_history
{
    public class MedicalHistoryService : IMedicalHistoryService
    {
        private readonly IOracleService _oracleService;
        public MedicalHistoryService(IOracleService oracleService)
        {
            _oracleService = oracleService;
        }
        public async Task DeleteMedicalHistoryAsync(int maHSBA, bool force = false)
        {
            var connection = _oracleService.GetConnection();
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");
            try
            {
                using var cmd = new OracleCommand("ADMIN_HOSPITAL.PKG_MEDICAL_RECORD.sp_DeleteHSBA", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.Add("P_MA_HSBA", OracleDbType.Int32).Value = maHSBA;
                cmd.Parameters.Add("P_FORCE", OracleDbType.Int32).Value = force ? 1 : 0;

                await cmd.ExecuteNonQueryAsync();
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to delete medical history: {ex.Message}", ex);
            }
        }

        public async Task<MedicalHistoryListModel> GetMedicalHistoryAsync(int page = 1, int pageSize = 20, string? search = null, string? date = null)
        {
            var connection = _oracleService.GetConnection();
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            var result = new MedicalHistoryListModel
            {
                Pagination = new PaginationInfo { CurrentPage = page, PageSize = pageSize }
            };

            try
            {
                using var cmd = new OracleCommand("ADMIN_HOSPITAL.PKG_MEDICAL_RECORD.sp_GetHSBAWithPagination", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.Add("P_PAGE_NUMBER", OracleDbType.Int32).Value = page;
                cmd.Parameters.Add("P_PAGE_SIZE", OracleDbType.Int32).Value = pageSize;
                cmd.Parameters.Add("P_SEARCH_TEXT", OracleDbType.NVarchar2).Value = (object?)search ?? DBNull.Value;
                cmd.Parameters.Add("P_SEARCH_DATE", OracleDbType.Varchar2).Value = (object?)date ?? DBNull.Value;
                var cursorParam = cmd.Parameters.Add("P_CURSOR", OracleDbType.RefCursor);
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
                    result.Items.Add(MapMedicalHistory(reader));
                }

                result.Pagination.TotalItems = totalCount;
                return result;
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to get medical history by id: {ex.Message}", ex);
            }
        }

        public async Task<MedicalHistoryModel?> GetMedicalHistoryByIdAsync(int maHSBA)
        {
            var connection = _oracleService.GetConnection();
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");
            try
            {
                using var cmd = new OracleCommand("ADMIN_HOSPITAL.PKG_MEDICAL_RECORD.sp_GetHSBAById", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.Add("P_MA_HSBA", OracleDbType.Int32).Value = maHSBA;
                var cursorParam = cmd.Parameters.Add("P_CURSOR", OracleDbType.RefCursor);
                cursorParam.Direction = ParameterDirection.Output;

                await cmd.ExecuteNonQueryAsync();
                using var reader = ((OracleRefCursor)cursorParam.Value).GetDataReader();
                if (await reader.ReadAsync())
                {
                    return MapMedicalHistory(reader);
                }

                return null;
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to get medical history by id: {ex.Message}", ex);
            }
        }

        public async Task UpdateMedicalHistoryInfoAsync(int maHSBA, string? chanDoan, string? dieuTri, string? ketLuan)
        {
            var connection = _oracleService.GetConnection();
            if (connection == null || connection.State  != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            try
            {
                using var cmd = new OracleCommand("ADMIN_HOSPITAL.PKG_MEDICAL_RECORD.sp_UpdateHSBA", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.Add("P_MA_HSBA", OracleDbType.Int32).Value = maHSBA;
                cmd.Parameters.Add("P_CHAN_DOAN", OracleDbType.Clob).Value = chanDoan;
                cmd.Parameters.Add("P_DIEU_TRI", OracleDbType.Clob).Value = dieuTri;
                cmd.Parameters.Add("P_KET_LUAN", OracleDbType.Clob).Value = ketLuan;

                await cmd.ExecuteNonQueryAsync();
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to update medical history: {ex.Message}", ex);
            }
        }

        public async Task<int> InsertMedicalHistoryAsync(int maBn, DateTime ngay, string? chanDoan, string? dieuTri, int maBs, string? maKhoa, string? ketLuan)
        {
            var connection = _oracleService.GetConnection();
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");
            try
            {
                using var cmd = new OracleCommand("ADMIN_HOSPITAL.PKG_MEDICAL_RECORD.sp_InsertHSBA", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.Add("P_MA_BN", OracleDbType.Int32).Value = maBn;
                cmd.Parameters.Add("P_NGAY", OracleDbType.Date).Value = ngay;
                cmd.Parameters.Add("P_CHAN_DOAN", OracleDbType.Clob).Value = chanDoan;
                cmd.Parameters.Add("P_DIEU_TRI", OracleDbType.Clob).Value = dieuTri;
                cmd.Parameters.Add("P_MA_BS", OracleDbType.Int32).Value = maBs;
                cmd.Parameters.Add("P_MA_KHOA", OracleDbType.Clob).Value = maKhoa;
                cmd.Parameters.Add("P_KET_LUAN", OracleDbType.Clob).Value = ketLuan;
                var outParam = cmd.Parameters.Add("O_MA_HSBA", OracleDbType.Int32);
                outParam.Direction = ParameterDirection.Output;

                await cmd.ExecuteNonQueryAsync();

                int maHSBA = Convert.ToInt32(outParam.Value.ToString());
                return maHSBA;
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to update medical history: {ex.Message}", ex);
            }
        }

        private static MedicalHistoryModel MapMedicalHistory(IDataRecord record)
        {
            return new MedicalHistoryModel
            {
                MaHsba = record.GetInt32Value("MA_HSBA"),
                MaBn = record.GetInt32Value("MA_BN"),
                Ngay = record.GetDateTimeValue("NGAY"),
                ChanDoan = record.GetStringValue("CHAN_DOAN"),
                DieuTri = record.GetStringValue("DIEU_TRI"),
                MaBs = record.GetInt32Value("MA_BS"),
                MaKhoa = record.GetNullableStringValue("MA_KHOA"),
                KetLuan = record.GetNullableStringValue("KET_LUAN")
            };
        }

        public async Task AllocateDoctorAsync(int maHsba, int maBs, string maKhoa)
        {
            var connection = _oracleService.GetConnection();
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            try
            {
                using var cmd = new OracleCommand("ADMIN_HOSPITAL.PKG_MEDICAL_RECORD.sp_AllocateDoctor", connection)
                {
                    CommandType = CommandType.StoredProcedure,
                    BindByName = true
                };
                cmd.Parameters.Add("P_MA_HSBA", OracleDbType.Int32).Value = maHsba;
                cmd.Parameters.Add("P_MA_BS", OracleDbType.Int32).Value = maBs;
                cmd.Parameters.Add("P_MA_KHOA", OracleDbType.Varchar2).Value = maKhoa;

                await cmd.ExecuteNonQueryAsync();
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to allocate doctor: {ex.Message}", ex);
            }
        }
    }
}
