using MigrationEngine.Domain.Entities;

namespace MigrationEngine.Application.Abstractions;

/// <summary>
/// Repository interface for MigrationJob SQL operations.
/// </summary>
public interface IMigrationJobRepository : IRepository<MigrationJob>
{
    /// <summary>
    /// Gets all jobs by company key.
    /// </summary>
    Task<IReadOnlyList<MigrationJob>> GetByCompanyKeyAsync(string companyKey, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all jobs by status.
    /// </summary>
    Task<IReadOnlyList<MigrationJob>> GetByStatusAsync(MigrationJobStatus status, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a job by correlation ID.
    /// </summary>
    Task<MigrationJob?> GetByCorrelationIdAsync(string correlationId, CancellationToken cancellationToken = default);
}
