using MigrationEngine.Domain.Entities;

namespace MigrationEngine.Application.Abstractions;

/// <summary>
/// Repository interface for MigrationJob NoSQL (DynamoDB) operations.
/// </summary>
public interface IMigrationJobNoSqlRepository
{
    /// <summary>
    /// Gets a job by its ID.
    /// </summary>
    Task<MigrationJob?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all jobs by company key (partition key query).
    /// </summary>
    Task<IReadOnlyList<MigrationJob>> GetByCompanyKeyAsync(string companyKey, CancellationToken cancellationToken = default);

    /// <summary>
    /// Saves a job (insert or update).
    /// </summary>
    Task SaveAsync(MigrationJob job, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a job by ID.
    /// </summary>
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
