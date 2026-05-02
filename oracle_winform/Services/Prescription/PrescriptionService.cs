using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using oracle_winform.Converters;
using oracle_winform.Types;
using System.Data;
using PrescriptionListModel = oracle_winform.Models.Prescription.PrescriptionList;
using PrescriptionModel = oracle_winform.Models.Prescription.Prescription;

namespace oracle_winform.Services.Prescription
{
    public class PrescriptionService : IPrescriptionService
    {
        private readonly IOracleService _oracleService;

        public PrescriptionService(IOracleService oracleService)
        {
            _oracleService = oracleService;
        }

        public async Task<PrescriptionListModel> GetPrescriptionsAsync(int maHsba, int page = 1, int pageSize = 20, string? search = null, string? date = null)
        {
            var connection = _oracleService.GetConnection();
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            var result = new PrescriptionListModel
            {
                Pagination = new PaginationInfo { CurrentPage = page, PageSize = pageSize }
            };

            try
            {
                using var cmd = new OracleCommand("ADMIN_HOSPITAL.PKG_PRESCRIPTION.sp_GetDonThuocWithPagination", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.Add("P_MA_HSBA", OracleDbType.Int32).Value = maHsba;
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

                    result.Items.Add(MapPrescription(reader));
                }

                result.Pagination.TotalItems = totalCount;
                return result;
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to get prescriptions: {ex.Message}", ex);
            }
        }

        public async Task<PrescriptionModel?> GetPrescriptionByKeyAsync(int maHsba, DateTime ngayDt, string tenThuoc)
        {
            var connection = _oracleService.GetConnection();
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            try
            {
                using var cmd = new OracleCommand("ADMIN_HOSPITAL.PKG_PRESCRIPTION.sp_GetDonThuocByKey", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.Add("P_MA_HSBA", OracleDbType.Int32).Value = maHsba;
                cmd.Parameters.Add("P_NGAY_DT", OracleDbType.Date).Value = ngayDt;
                cmd.Parameters.Add("P_TEN_THUOC", OracleDbType.NVarchar2).Value = tenThuoc;

                var cursorParam = cmd.Parameters.Add("P_CURSOR", OracleDbType.RefCursor);
                cursorParam.Direction = ParameterDirection.Output;

                await cmd.ExecuteNonQueryAsync();

                using var reader = ((OracleRefCursor)cursorParam.Value).GetDataReader();
                if (await reader.ReadAsync())
                {
                    return MapPrescription(reader);
                }

                return null;
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to get prescription by key: {ex.Message}", ex);
            }
        }

        public async Task InsertPrescriptionAsync(PrescriptionModel prescription)
        {
            var connection = _oracleService.GetConnection();
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            try
            {
                using var cmd = new OracleCommand("ADMIN_HOSPITAL.PKG_PRESCRIPTION.sp_InsertDonThuoc", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.Add("P_MA_HSBA", OracleDbType.Int32).Value = prescription.MaHsba;
                cmd.Parameters.Add("P_NGAY_DT", OracleDbType.Date).Value = prescription.NgayDt;
                cmd.Parameters.Add("P_TEN_THUOC", OracleDbType.NVarchar2).Value = prescription.TenThuoc;
                cmd.Parameters.Add("P_LIEU_DUNG", OracleDbType.Clob).Value = (object?)prescription.LieuDung ?? DBNull.Value;

                await cmd.ExecuteNonQueryAsync();
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to insert prescription: {ex.Message}", ex);
            }
        }

        public async Task UpdatePrescriptionAsync(PrescriptionModel prescription, DateTime ngayDtOld, string tenThuocOld)
        {
            var connection = _oracleService.GetConnection();
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            try
            {
                using var cmd = new OracleCommand("ADMIN_HOSPITAL.PKG_PRESCRIPTION.sp_UpdateDonThuoc", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.Add("P_MA_HSBA", OracleDbType.Int32).Value = prescription.MaHsba;
                cmd.Parameters.Add("P_NGAY_DT_OLD", OracleDbType.Date).Value = ngayDtOld;
                cmd.Parameters.Add("P_TEN_THUOC_OLD", OracleDbType.NVarchar2).Value = tenThuocOld;

                var pNgayDt = cmd.Parameters.Add("P_NGAY_DT", OracleDbType.Date);
                if (prescription.NgayDt == default(DateTime)) pNgayDt.Value = DBNull.Value;
                else pNgayDt.Value = prescription.NgayDt;

                var pTenThuoc = cmd.Parameters.Add("P_TEN_THUOC", OracleDbType.NVarchar2);
                if (string.IsNullOrEmpty(prescription.TenThuoc)) pTenThuoc.Value = DBNull.Value;
                else pTenThuoc.Value = prescription.TenThuoc;

                cmd.Parameters.Add("P_LIEU_DUNG", OracleDbType.Clob).Value = (object?)prescription.LieuDung ?? DBNull.Value;

                await cmd.ExecuteNonQueryAsync();
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to update prescription: {ex.Message}", ex);
            }
        }

        public async Task DeletePrescriptionAsync(int maHsba, DateTime ngayDt, string tenThuoc)
        {
            var connection = _oracleService.GetConnection();
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            try
            {
                using var cmd = new OracleCommand("ADMIN_HOSPITAL.PKG_PRESCRIPTION.sp_DeleteDonThuoc", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.Add("P_MA_HSBA", OracleDbType.Int32).Value = maHsba;
                cmd.Parameters.Add("P_NGAY_DT", OracleDbType.Date).Value = ngayDt;
                cmd.Parameters.Add("P_TEN_THUOC", OracleDbType.NVarchar2).Value = tenThuoc;

                await cmd.ExecuteNonQueryAsync();
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to delete prescription: {ex.Message}", ex);
            }
        }

        private static PrescriptionModel MapPrescription(IDataRecord record)
        {
            return new PrescriptionModel
            {
                MaHsba = record.GetInt32Value("MA_HSBA"),
                NgayDt = record.GetDateTimeValue("NGAY_DT"),
                TenThuoc = record.GetStringValue("TEN_THUOC"),
                LieuDung = record.GetNullableStringValue("LIEU_DUNG")
            };
        }
    }
}
