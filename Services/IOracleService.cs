using Oracle.ManagedDataAccess.Client;
using oracle_access_control.Models;

namespace oracle_access_control.Services
{
    public interface IOracleService
    {
        void InitializeConnection(OracleConnectionConfig config);
        Task<(bool Success, string Message)> TestConnectionAsync(OracleConnectionConfig config);
        OracleConnection? GetConnection();
        void CloseConnection();
    }
}
