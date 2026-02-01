using Microsoft.EntityFrameworkCore;

namespace MigrationEngine.Infrastructure.Persistence.Context;

/// <summary>
/// Interface for SQL database context (EF Core).
/// </summary>
public interface ISqlContext
{
    /// <summary>
    /// Gets the DbSet for the specified entity type.
    /// </summary>
    DbSet<TEntity> Set<TEntity>() where TEntity : class;

    /// <summary>
    /// Saves all changes made in this context to the database.
    /// </summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
