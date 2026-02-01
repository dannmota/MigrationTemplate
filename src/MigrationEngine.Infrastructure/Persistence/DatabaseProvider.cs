namespace MigrationEngine.Infrastructure.Persistence;

/// <summary>
/// Supported SQL database providers.
/// </summary>
public enum SqlProvider
{
    SqlServer,
    PostgreSql,
    InMemory
}

/// <summary>
/// Supported NoSQL database providers.
/// </summary>
public enum NoSqlProvider
{
    DynamoDb,
    MongoDb,
    CosmosDb
}

/// <summary>
/// Configuration options for SQL database persistence.
/// </summary>
public class SqlDatabaseOptions
{
    public const string SectionName = "Database:Sql";

    /// <summary>
    /// Enable SQL database.
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// The SQL database provider to use.
    /// </summary>
    public SqlProvider Provider { get; set; } = SqlProvider.SqlServer;

    /// <summary>
    /// Connection string for the SQL database.
    /// </summary>
    public string ConnectionString { get; set; } = string.Empty;

    /// <summary>
    /// Enable sensitive data logging (development only).
    /// </summary>
    public bool EnableSensitiveDataLogging { get; set; } = false;

    /// <summary>
    /// Enable detailed errors (development only).
    /// </summary>
    public bool EnableDetailedErrors { get; set; } = false;

    /// <summary>
    /// Command timeout in seconds.
    /// </summary>
    public int CommandTimeout { get; set; } = 30;

    /// <summary>
    /// Enable automatic migrations on startup.
    /// </summary>
    public bool EnableAutoMigration { get; set; } = false;
}

/// <summary>
/// Configuration options for NoSQL database persistence.
/// </summary>
public class NoSqlDatabaseOptions
{
    public const string SectionName = "Database:NoSql";

    /// <summary>
    /// Enable NoSQL database.
    /// </summary>
    public bool Enabled { get; set; } = false;

    /// <summary>
    /// The NoSQL database provider to use.
    /// </summary>
    public NoSqlProvider Provider { get; set; } = NoSqlProvider.DynamoDb;

    /// <summary>
    /// Connection string or service URL for the NoSQL database.
    /// </summary>
    public string ConnectionString { get; set; } = string.Empty;

    /// <summary>
    /// AWS Region (for DynamoDB).
    /// </summary>
    public string? Region { get; set; }

    /// <summary>
    /// Database name (for MongoDB/CosmosDB).
    /// </summary>
    public string? DatabaseName { get; set; }

    /// <summary>
    /// Table/Collection prefix.
    /// </summary>
    public string TablePrefix { get; set; } = "MigrationEngine_";
}
