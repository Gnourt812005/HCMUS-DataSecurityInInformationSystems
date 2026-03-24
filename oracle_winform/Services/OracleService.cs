using Oracle.ManagedDataAccess.Client;
using oracle_winform.Types;
using System.Data;

namespace oracle_winform.Services
{
    /// <summary>
    /// Oracle Connection Manager - Handles database connection lifecycle
    /// </summary>
    public class OracleService : IOracleService
    {
        private OracleConnection? _connection;
        private static string? _host;
        private static string? _port;
        private static string? _serviceName;

        /// <summary>
        /// Load database configuration from .env file
        /// </summary>
        public static void LoadDatabaseConfig()
        {
            try
            {
                var envPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ".env");
                if (!File.Exists(envPath))
                {
                    throw new FileNotFoundException($".env file not found at: {envPath}");
                }

                var envVars = ParseEnvFile(envPath);

                _host = GetEnvValue(envVars, "ORACLE_HOST");
                _port = GetEnvValue(envVars, "ORACLE_PORT");
                _serviceName = GetEnvValue(envVars, "ORACLE_SERVICE_NAME");

                if (string.IsNullOrEmpty(_host) || string.IsNullOrEmpty(_port) || string.IsNullOrEmpty(_serviceName))
                {
                    throw new InvalidOperationException("Missing required environment variables: ORACLE_HOST, ORACLE_PORT, or ORACLE_SERVICE_NAME");
                }

                System.Diagnostics.Debug.WriteLine($"[OracleService] Config loaded - Host: {_host}, Port: {_port}, Service: {_serviceName}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[OracleService] ERROR loading .env: {ex.Message}");
                throw;
            }
        }

        private static Dictionary<string, string> ParseEnvFile(string envPath)
        {
            var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (var rawLine in File.ReadAllLines(envPath))
            {
                var line = rawLine.Trim();
                if (string.IsNullOrWhiteSpace(line) || line.StartsWith('#'))
                    continue;

                var separatorIndex = line.IndexOf('=');
                if (separatorIndex <= 0)
                    continue;

                var key = line[..separatorIndex].Trim();
                var value = line[(separatorIndex + 1)..].Trim();

                if ((value.StartsWith('"') && value.EndsWith('"')) ||
                    (value.StartsWith('\'') && value.EndsWith('\'')))
                {
                    value = value[1..^1];
                }

                result[key] = value;
            }

            return result;
        }

        private static string? GetEnvValue(Dictionary<string, string> envVars, string key)
        {
            if (envVars.TryGetValue(key, out var fileValue) && !string.IsNullOrWhiteSpace(fileValue))
            {
                return fileValue;
            }

            return Environment.GetEnvironmentVariable(key);
        }

        /// <summary>
        /// Initialize and open a persistent connection to Oracle Database
        /// </summary>
        public void InitializeConnection(OracleConnectionConfig config)
        {
            System.Diagnostics.Debug.WriteLine("[OracleService] InitializeConnection called");
            System.Diagnostics.Debug.WriteLine($"[OracleService] Connecting as: {config.Username} (IsSysDba: {config.IsSysDba})");

            if (string.IsNullOrEmpty(_host))
            {
                throw new InvalidOperationException("Database configuration not loaded. Call LoadDatabaseConfig() first.");
            }

            // close old connection before creating new one
            if (_connection != null)
            {
                System.Diagnostics.Debug.WriteLine($"[OracleService] Closing existing connection (User: {GetCurrentUser()})");
                try
                {
                    if (_connection.State == ConnectionState.Open)
                        _connection.Close();
                    _connection.Dispose();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[OracleService] Warning: Error closing old connection: {ex.Message}");
                }
                _connection = null;
            }

            var dbaMode = config.IsSysDba ? "DBA Privilege=SYSDBA;" : string.Empty;
            var connectionString = $"Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST={_host})(PORT={_port}))(CONNECT_DATA=(SERVICE_NAME={_serviceName})));User Id={config.Username};Password={config.Password};{dbaMode}";

            _connection = new OracleConnection(connectionString);
            _connection.Open();

            System.Diagnostics.Debug.WriteLine($"[OracleService] ? New connection established. User: {GetCurrentUser()}, State: {_connection.State}");
        }

        /// <summary>
        /// Test connection without persisting it
        /// </summary>
        public async Task<(bool Success, string Message)> TestConnectionAsync(OracleConnectionConfig config)
        {
            System.Diagnostics.Debug.WriteLine("[OracleService] TestConnectionAsync called");

            if (string.IsNullOrEmpty(_host))
            {
                return (false, "Database configuration not loaded.");
            }

            try
            {
                var dbaMode = config.IsSysDba ? "DBA Privilege=SYSDBA;" : string.Empty;
                var connectionString = $"Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST={_host})(PORT={_port}))(CONNECT_DATA=(SERVICE_NAME={_serviceName})));User Id={config.Username};Password={config.Password};{dbaMode}";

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
                System.Diagnostics.Debug.WriteLine("[OracleService] WARNING: Connection is not open!");
            }

            return _connection;
        }

        /// <summary>
        /// Get current connected username for debugging
        /// </summary>
        private string GetCurrentUser()
        {
            try
            {
                if (_connection == null || _connection.State != ConnectionState.Open)
                    return "N/A";

                using var cmd = _connection.CreateCommand();
                cmd.CommandText = "SELECT USER FROM DUAL";
                var result = cmd.ExecuteScalar();
                return result?.ToString() ?? "Unknown";
            }
            catch
            {
                return "Error";
            }
        }

        /// <summary>
        /// Close and dispose the current connection
        /// </summary>
        public void CloseConnection()
        {
            System.Diagnostics.Debug.WriteLine("[OracleService] CloseConnection called");

            if (_connection != null)
            {
                try
                {
                    if (_connection.State == ConnectionState.Open)
                    {
                        var user = GetCurrentUser();
                        _connection.Close();
                        System.Diagnostics.Debug.WriteLine($"[OracleService] ? Connection closed for user: {user}");
                    }
                    _connection.Dispose();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[OracleService] Warning: Error closing connection: {ex.Message}");
                }
                finally
                {
                    _connection = null;
                }
            }
        }
    }
}
