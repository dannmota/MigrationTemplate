using MigrationEngine.Domain.Entities;

namespace MigrationEngine.Application.Abstractions;

/// <summary>
/// Interface for MigrationJob cache operations.
/// </summary>
public interface IMigrationJobCacheService
{
    Task<MigrationJob?> GetByIdAsync(Guid jobId, CancellationToken cancellationToken = default);
    Task SetAsync(MigrationJob job, TimeSpan? expiration = null, CancellationToken cancellationToken = default);
    Task<MigrationJob?> GetOrLoadAsync(Guid jobId, Func<Task<MigrationJob?>> factory, TimeSpan? expiration = null, CancellationToken cancellationToken = default);
    Task RemoveAsync(Guid jobId, CancellationToken cancellationToken = default);
    Task InvalidateOnStatusChangeAsync(Guid jobId, CancellationToken cancellationToken = default);
}
