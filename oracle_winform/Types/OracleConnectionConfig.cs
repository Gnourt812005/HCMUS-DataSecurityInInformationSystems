namespace oracle_winform.Types
{
    /// <summary>
    /// User credentials for Oracle connection (Host/Port/Service from .env)
    /// </summary>
    public class OracleConnectionConfig
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool IsSysDba { get; set; }
    }
}
