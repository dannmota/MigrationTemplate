namespace MigrationEngine.Infrastructure.Cache;

/// <summary>
/// Configuration options for caching (Redis).
/// </summary>
public class CacheOptions
{
    public const string SectionName = "Cache";

    /// <summary>
    /// Redis connection string.
    /// </summary>
    public string ConnectionString { get; set; } = "localhost:6379";

    /// <summary>
    /// Instance name prefix for cache keys.
    /// </summary>
    public string InstanceName { get; set; } = "MigrationEngine:";

    /// <summary>
    /// Default cache expiration in minutes.
    /// </summary>
    public int DefaultExpirationMinutes { get; set; } = 60;

    /// <summary>
    /// Enable distributed caching.
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Connection timeout in milliseconds.
    /// </summary>
    public int ConnectTimeout { get; set; } = 5000;

    /// <summary>
    /// Sync timeout in milliseconds.
    /// </summary>
    public int SyncTimeout { get; set; } = 5000;

    /// <summary>
    /// Allow admin operations.
    /// </summary>
    public bool AllowAdmin { get; set; } = false;

    /// <summary>
    /// Abort on connect fail.
    /// </summary>
    public bool AbortOnConnectFail { get; set; } = false;
}
