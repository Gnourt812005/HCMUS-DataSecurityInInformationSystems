using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using oracle_winform.Converters;
using NotificationListModel = oracle_winform.Models.Notification.NotificationList;
using NotificationModel = oracle_winform.Models.Notification.Notification;
using oracle_winform.Types;
using System.Data;

namespace oracle_winform.Services.Notification
{
    public class NotificationService : INotificationService
    {
        private readonly IOracleService _oracleService;

        public NotificationService(IOracleService oracleService)
        {
            _oracleService = oracleService;
        }

        public async Task<NotificationListModel> GetThongBaoWithPaginationAsync(int page = 1, int pageSize = 20, string? search = null, string? date = null)
        {
            var connection = _oracleService.GetConnection();
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            var result = new NotificationListModel
            {
                Pagination = new PaginationInfo { CurrentPage = page, PageSize = pageSize }
            };

            try
            {
                using var cmd = new OracleCommand("ADMIN_HOSPITAL.PKG_NOTIFICATION.sp_GetThongBaoWithPagination", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.Add("p_page_number", OracleDbType.Int32).Value = page;
                cmd.Parameters.Add("p_page_size", OracleDbType.Int32).Value = pageSize;
                cmd.Parameters.Add("p_search_text", OracleDbType.NVarchar2).Value = (object?)search ?? DBNull.Value;
                cmd.Parameters.Add("p_search_date", OracleDbType.NVarchar2).Value = (object?)date ?? DBNull.Value;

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

                    result.Items.Add(MapNotificationRow(reader));
                }

                result.Pagination.TotalItems = totalCount;
                return result;
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to get notifications: {ex.Message}", ex);
            }
        }

        public async Task InsertThongBaoAsync(NotificationModel thongBao, string olsLabel)
        {
            var connection = _oracleService.GetConnection();
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            if (string.IsNullOrWhiteSpace(olsLabel))
                throw new ArgumentException("OLS label is required", nameof(olsLabel));

            try
            {
                using var cmd = new OracleCommand("ADMIN_HOSPITAL.PKG_NOTIFICATION.sp_InsertThongBao", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.Add("p_noi_dung", OracleDbType.Clob).Value = thongBao.NoiDung;
                cmd.Parameters.Add("p_ngaygio", OracleDbType.Date).Value = thongBao.NgayGio;
                cmd.Parameters.Add("p_diadiem", OracleDbType.NVarchar2).Value = thongBao.DiaDiem;
                cmd.Parameters.Add("p_ols_label", OracleDbType.Varchar2).Value = olsLabel.Trim().ToUpperInvariant();

                await cmd.ExecuteNonQueryAsync();
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to insert notification: {ex.Message}", ex);
            }
        }

        public async Task UpdateThongBaoAsync(NotificationModel thongBao)
        {
            var connection = _oracleService.GetConnection();
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            try
            {
                using var cmd = new OracleCommand("ADMIN_HOSPITAL.PKG_NOTIFICATION.sp_UpdateThongBao", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.Add("p_ma_tb", OracleDbType.Int32).Value = thongBao.MaTB;
                cmd.Parameters.Add("p_noi_dung", OracleDbType.Clob).Value = thongBao.NoiDung;
                cmd.Parameters.Add("p_ngaygio", OracleDbType.Date).Value = thongBao.NgayGio;
                cmd.Parameters.Add("p_diadiem", OracleDbType.NVarchar2).Value = thongBao.DiaDiem;

                await cmd.ExecuteNonQueryAsync();
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to update notification: {ex.Message}", ex);
            }
        }

        public async Task DeleteThongBaoAsync(int maTB)
        {
            var connection = _oracleService.GetConnection();
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            try
            {
                using var cmd = new OracleCommand("ADMIN_HOSPITAL.PKG_NOTIFICATION.sp_DeleteThongBao", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.Add("p_ma_tb", OracleDbType.Int32).Value = maTB;

                await cmd.ExecuteNonQueryAsync();
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to delete notification: {ex.Message}", ex);
            }
        }

        private static NotificationModel MapNotificationRow(IDataRecord record)
        {
            return new NotificationModel
            {
                MaTB = record.GetInt32Value("MA_TB"),
                NoiDung = record.GetNullableStringValue("NOI_DUNG") ?? string.Empty,
                NgayGio = record.GetDateTimeValue("NGAYGIO"),
                DiaDiem = record.GetNullableStringValue("DIADIEM") ?? string.Empty
            };
        }
    }
}