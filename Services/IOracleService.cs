using oracle_access_control.Models;

namespace oracle_access_control.Services
{
    public interface IOracleService
    {
        Task<(bool Success, string Message)> TestConnectionAsync(OracleConnectionConfig config);
    }
}
