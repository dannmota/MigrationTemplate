namespace MigrationEngine.Infrastructure.Persistence.Context;

/// <summary>
/// Interface for DynamoDB context.
/// TODO: Implement with your company's DynamoDB SDK.
/// </summary>
public interface IDynamoContext : INoSqlContext
{
    /// <summary>
    /// Gets an item by its partition key and optional sort key.
    /// </summary>
    Task<T?> GetItemAsync<T>(string partitionKey, string? sortKey = null, CancellationToken cancellationToken = default)
        where T : class;

    /// <summary>
    /// Puts an item into the table.
    /// </summary>
    Task PutItemAsync<T>(T item, CancellationToken cancellationToken = default)
        where T : class;

    /// <summary>
    /// Deletes an item by its key.
    /// </summary>
    Task DeleteItemAsync(string partitionKey, string? sortKey = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Queries items by partition key.
    /// </summary>
    Task<IReadOnlyList<T>> QueryAsync<T>(string partitionKey, CancellationToken cancellationToken = default)
        where T : class;

    /// <summary>
    /// Scans all items in the table.
    /// </summary>
    Task<IReadOnlyList<T>> ScanAsync<T>(CancellationToken cancellationToken = default)
        where T : class;
}

/// <summary>
/// Base interface for all NoSQL contexts.
/// </summary>
public interface INoSqlContext
{
    /// <summary>
    /// Gets the provider type.
    /// </summary>
    NoSqlProvider Provider { get; }

    /// <summary>
    /// Checks if the connection is healthy.
    /// </summary>
    Task<bool> IsHealthyAsync(CancellationToken cancellationToken = default);
}
