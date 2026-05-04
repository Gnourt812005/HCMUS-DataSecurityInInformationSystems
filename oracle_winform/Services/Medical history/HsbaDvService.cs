using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using oracle_winform.Converters;
using oracle_winform.Types;
using System;
using System.Data;
using System.Threading.Tasks;

using MedicalHistoryServiceModel = oracle_winform.Models.Medical_history.MedicalHistoryService;
using MedicalHistoryServiceListModel = oracle_winform.Models.Medical_history.MedicalHistoryServiceList;

namespace oracle_winform.Services.Medical_history
{
    public class HsbaDvService : IHsbaDvService
    {
        private readonly IOracleService _oracleService;

        public HsbaDvService(IOracleService oracleService)
        {
            _oracleService = oracleService;
        }

        public async Task<MedicalHistoryServiceListModel> GetHsbaDvKtvAsync(int page = 1, int pageSize = 20, string? search = null)
        {
            var connection = _oracleService.GetConnection();
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            // Sử dụng Alias
            var result = new MedicalHistoryServiceListModel
            {
                Pagination = new PaginationInfo { CurrentPage = page, PageSize = pageSize }
            };

            try
            {
                using var cmd = new OracleCommand("ADMIN_HOSPITAL.PKG_HSBA_DV.sp_GetHSBADV_KTVWithPagination", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.Add("p_page_number", OracleDbType.Int32).Value = page;
                cmd.Parameters.Add("p_page_size", OracleDbType.Int32).Value = pageSize;
                cmd.Parameters.Add("p_search_text", OracleDbType.NVarchar2).Value = (object?)search ?? DBNull.Value;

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
                    result.Items.Add(MapHsbaDv(reader));
                }

                result.Pagination.TotalItems = totalCount;
                return result;
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to get HSBA_DV list: {ex.Message}", ex);
            }
        }

        public async Task<List<MedicalHistoryServiceModel>> GetHsbaDvDetailAsync(int maHsba)
        {
            var connection = _oracleService.GetConnection();
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            try
            {
                using var cmd = new OracleCommand("ADMIN_HOSPITAL.PKG_HSBA_DV.sp_GetHSBADV_Detail", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.Add("p_ma_hsba", OracleDbType.Int32).Value = maHsba;

                var cursorParam = cmd.Parameters.Add("p_cursor", OracleDbType.RefCursor);
                cursorParam.Direction = ParameterDirection.Output;

                await cmd.ExecuteNonQueryAsync();
                using var reader = ((OracleRefCursor)cursorParam.Value).GetDataReader();
                var res = new List<MedicalHistoryServiceModel>();

                while (await reader.ReadAsync())
                {
                    res.Add(MapHsbaDv(reader));
                }

                return res;
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to get HSBA_DV detail: {ex.Message}", ex);
            }
        }

        public async Task InsertHsbaDvAsync(int maHsba, string loaiDv, DateTime ngayDv, int? maKtv = null)
        {
            var connection = _oracleService.GetConnection();
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            try
            {
                using var cmd = new OracleCommand("ADMIN_HOSPITAL.PKG_HSBA_DV.sp_InsertHsbaDv", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.Add("p_ma_hsba", OracleDbType.Int32).Value = maHsba;
                cmd.Parameters.Add("p_loai_dv", OracleDbType.NVarchar2).Value = loaiDv;
                cmd.Parameters.Add("p_ngay_dv", OracleDbType.Date).Value = ngayDv;
                cmd.Parameters.Add("p_ma_ktv", OracleDbType.Int32).Value = maKtv;

                await cmd.ExecuteNonQueryAsync();
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to insert HSBA_DV: {ex.Message}", ex);
            }
        }

        public async Task UpdateKetQuaHsbaDvAsync(int maHsba, string loaiDv, DateTime ngayDv, string ketQua)
        {
            var connection = _oracleService.GetConnection();
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            try
            {
                using var cmd = new OracleCommand("ADMIN_HOSPITAL.PKG_HSBA_DV.sp_UpdateKetQuaHsbaDv", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.Add("p_ma_hsba", OracleDbType.Int32).Value = maHsba;
                cmd.Parameters.Add("p_loai_dv", OracleDbType.NVarchar2).Value = loaiDv;
                cmd.Parameters.Add("p_ngay_dv", OracleDbType.Date).Value = ngayDv;
                cmd.Parameters.Add("p_ket_qua", OracleDbType.Clob).Value = ketQua;

                await cmd.ExecuteNonQueryAsync();
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to update KET_QUA: {ex.Message}", ex);
            }
        }

        public async Task UpdateMaKtvHsbaDvAsync(int maHsba, string loaiDv, DateTime ngayDv, int maKtv)
        {
            var connection = _oracleService.GetConnection();
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            try
            {
                using var cmd = new OracleCommand("ADMIN_HOSPITAL.PKG_HSBA_DV.sp_UpdateMaKtvHsbaDv", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.Add("p_ma_hsba", OracleDbType.Int32).Value = maHsba;
                cmd.Parameters.Add("p_loai_dv", OracleDbType.NVarchar2).Value = loaiDv;
                cmd.Parameters.Add("p_ngay_dv", OracleDbType.Date).Value = ngayDv;
                cmd.Parameters.Add("p_ma_ktv", OracleDbType.Int32).Value = maKtv;

                await cmd.ExecuteNonQueryAsync();
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to update MA_KTV: {ex.Message}", ex);
            }
        }

        public async Task DeleteHsbaDvAsync(int maHsba, string loaiDv, DateTime ngayDv)
        {
            var connection = _oracleService.GetConnection();
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            try
            {
                using var cmd = new OracleCommand("ADMIN_HOSPITAL.PKG_HSBA_DV.sp_DeleteHsbaDv", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.Add("p_ma_hsba", OracleDbType.Int32).Value = maHsba;
                cmd.Parameters.Add("p_loai_dv", OracleDbType.NVarchar2).Value = loaiDv;
                cmd.Parameters.Add("p_ngay_dv", OracleDbType.Date).Value = ngayDv;

                await cmd.ExecuteNonQueryAsync();
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to delete HSBA_DV: {ex.Message}", ex);
            }
        }

        // Thay đổi kiểu trả về thành Alias (MedicalHistoryServiceModel)
        private static MedicalHistoryServiceModel MapHsbaDv(IDataRecord record)
        {
            // Trình biên dịch giờ đã hiểu đây là Model
            return new MedicalHistoryServiceModel
            {
                MaHsba = record.GetInt32Value("MA_HSBA"),
                LoaiDv = record.GetStringValue("LOAI_DV"),
                NgayDv = record.GetDateTimeValue("NGAY_DV"),
                MaKtv = record.GetNullableInt32Value("MA_KTV"),
                KetQua = record.GetNullableStringValue("KET_QUA")
            };
        }
    }
}  
