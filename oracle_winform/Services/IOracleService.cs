using Oracle.ManagedDataAccess.Client;
using oracle_winform.Models;
using oracle_winform.Types;

namespace oracle_winform.Services
{
    public interface IOracleService
    {
        void InitializeConnection(OracleConnectionConfig config);
        Task<(bool Success, string Message)> TestConnectionAsync(OracleConnectionConfig config);
        OracleConnection? GetConnection();
        void CloseConnection();
    }
}
