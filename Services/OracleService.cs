using Oracle.ManagedDataAccess.Client;
using oracle_access_control.Models;
using System.Data;

namespace oracle_access_control.Services
{
    /// <summary>
    /// Oracle Connection Manager - Handles database connection lifecycle
    /// </summary>
    public class OracleService : IOracleService
    {
        private OracleConnection? _connection;

        /// <summary>
        /// Initialize and open a persistent connection to Oracle Database
        /// </summary>
        public void InitializeConnection(OracleConnectionConfig config)
        {
            System.Diagnostics.Debug.WriteLine("[OracleService] InitializeConnection called");
            
            if (_connection != null && _connection.State == ConnectionState.Open)
            {
                System.Diagnostics.Debug.WriteLine("[OracleService] Connection already open, skipping initialization");
                return;
            }

            var dbaMode = config.IsSysDba ? "DBA Privilege=SYSDBA;" : string.Empty;
            var connectionString = $"Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST={config.Host})(PORT={config.Port}))(CONNECT_DATA=(SERVICE_NAME={config.ServiceName})));User Id={config.Username};Password={config.Password};{dbaMode}";
            
            _connection = new OracleConnection(connectionString);
            _connection.Open();
            
            System.Diagnostics.Debug.WriteLine($"[OracleService] ? Connection established. State: {_connection.State}");
        }

        /// <summary>
        /// Test connection without persisting it
        /// </summary>
        public async Task<(bool Success, string Message)> TestConnectionAsync(OracleConnectionConfig config)
        {
            System.Diagnostics.Debug.WriteLine("[OracleService] TestConnectionAsync called");
            
            try
            {
                var dbaMode = config.IsSysDba ? "DBA Privilege=SYSDBA;" : string.Empty;
                var connectionString = $"Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST={config.Host})(PORT={config.Port}))(CONNECT_DATA=(SERVICE_NAME={config.ServiceName})));User Id={config.Username};Password={config.Password};{dbaMode}";

                using var connection = new OracleConnection(connectionString);
                await connection.OpenAsync();

                var version = connection.ServerVersion;
                await connection.CloseAsync();

                System.Diagnostics.Debug.WriteLine($"[OracleService] ? Test connection successful. Version: {version}");
                return (true, $"Connected successfully! Oracle version: {version}");
            }
            catch (OracleException ex)
            {
                System.Diagnostics.Debug.WriteLine($"[OracleService] ? Oracle Error: {ex.Message}");
                return (false, $"Oracle Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[OracleService] ? Connection failed: {ex.Message}");
                return (false, $"Connection failed: {ex.Message}");
            }
        }

        /// <summary>
        /// Get the current active connection (used by domain services)
        /// </summary>
        public OracleConnection? GetConnection()
        {
            System.Diagnostics.Debug.WriteLine($"[OracleService] GetConnection called. State: {_connection?.State}");
            
            if (_connection == null || _connection.State != ConnectionState.Open)
            {
                System.Diagnostics.Debug.WriteLine("[OracleService] ?? WARNING: Connection is not open!");
            }
            
            return _connection;
        }
    }
}
