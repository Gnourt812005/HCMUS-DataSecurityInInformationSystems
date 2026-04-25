using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using oracle_winform.Converters;
using AuditOptionListModel = oracle_winform.Models.Audit.AuditOptionList;
using AuditOptionModel = oracle_winform.Models.Audit.AuditOption;
using oracle_winform.Types;
using System.Data;

namespace oracle_winform.Services.Audit
{
    public class AuditOptionService : IAuditOptionService
    {
        private readonly IOracleService _oracleService;

        public AuditOptionService(IOracleService oracleService)
        {
            _oracleService = oracleService;
        }

        public async Task<AuditOptionListModel> GetAuditOptsWithPaginationAsync(int page = 1, int pageSize = 20, string? search = null)
        {
            var connection = _oracleService.GetConnection();
            if (connection == null || connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Database connection is not open");

            var result = new AuditOptionListModel
            {
                Pagination = new PaginationInfo { CurrentPage = page, PageSize = pageSize }
            };

            try
            {
                using var cmd = new OracleCommand("ADMIN_HOSPITAL.sp_GetAuditOptsWithPagination", connection)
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

                    result.Items.Add(MapAuditOptionRow(reader));
                }

                result.Pagination.TotalItems = totalCount;
                return result;
            }
            catch (OracleException ex)
            {
                throw new InvalidOperationException($"Failed to get audit options: {ex.Message}", ex);
            }
        }

        private static AuditOptionModel MapAuditOptionRow(IDataRecord record)
        {
            return new AuditOptionModel
            {
                Owner = record.GetNullableStringValue("OWNER") ?? string.Empty,
                ObjectName = record.GetNullableStringValue("OBJECT_NAME") ?? string.Empty,
                ObjectType = record.GetNullableStringValue("OBJECT_TYPE") ?? string.Empty,
                Sel = record.GetNullableStringValue("SEL") ?? string.Empty,
                Upd = record.GetNullableStringValue("UPD") ?? string.Empty,
                Ins = record.GetNullableStringValue("INS") ?? string.Empty,
                Del = record.GetNullableStringValue("DEL") ?? string.Empty,
                Gra = record.GetNullableStringValue("GRA") ?? string.Empty,
                Alt = record.GetNullableStringValue("ALT") ?? string.Empty,
                Aud = record.GetNullableStringValue("AUD") ?? string.Empty,
                Com = record.GetNullableStringValue("COM") ?? string.Empty,
                Ind = record.GetNullableStringValue("IND") ?? string.Empty,
                Loc = record.GetNullableStringValue("LOC") ?? string.Empty,
                Ren = record.GetNullableStringValue("REN") ?? string.Empty,
                Exe = record.GetNullableStringValue("EXE") ?? string.Empty,
                Cre = record.GetNullableStringValue("CRE") ?? string.Empty,
                Rea = record.GetNullableStringValue("REA") ?? string.Empty,
                Wri = record.GetNullableStringValue("WRI") ?? string.Empty,
                Fbk = record.GetNullableStringValue("FBK") ?? string.Empty
            };
        }
    }
}
