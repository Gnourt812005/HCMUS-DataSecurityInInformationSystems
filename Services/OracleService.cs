using Oracle.ManagedDataAccess.Client;
using oracle_access_control.Models;

namespace oracle_access_control.Services
{
    public class OracleService : IOracleService
    {
        public async Task<(bool Success, string Message)> TestConnectionAsync(OracleConnectionConfig config)
        {
            try
            {
                var dbaMode = config.IsSysDba ? "DBA Privilege=SYSDBA;" : string.Empty;
                var connectionString = $"Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST={config.Host})(PORT={config.Port}))(CONNECT_DATA=(SERVICE_NAME={config.ServiceName})));User Id={config.Username};Password={config.Password};{dbaMode}";

                using var connection = new OracleConnection(connectionString);
                await connection.OpenAsync();

                var version = connection.ServerVersion;
                await connection.CloseAsync();

                return (true, $"Connected successfully! Oracle version: {version}");
            }
            catch (OracleException ex)
            {
                return (false, $"Oracle Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                return (false, $"Connection failed: {ex.Message}");
            }
        }
    }
}
