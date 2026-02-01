using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MigrationEngine.Application.Abstractions;
using MigrationEngine.Domain.Common;
using MigrationEngine.Domain.Entities;
using MigrationEngine.Infrastructure.Persistence.Context;

namespace MigrationEngine.Infrastructure.Persistence.Repositories;

/// <summary>
/// SQL repository implementation for MigrationJob using Entity Framework Core.
/// Demonstrates CorrelationId usage in logging for SQL operations.
/// </summary>
public class MigrationJobRepository : BaseRepository<MigrationJob>, IMigrationJobRepository
{
    private readonly ICorrelationIdProvider _correlationIdProvider;
    private readonly ILogger<MigrationJobRepository> _logger;

    public MigrationJobRepository(
        MigrationDbContext context,
        ICorrelationIdProvider correlationIdProvider,
        ILogger<MigrationJobRepository> logger) : base(context)
    {
        _correlationIdProvider = correlationIdProvider;
        _logger = logger;
    }

    public override async Task<MigrationJob?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug(
            "[SQL SELECT] Getting MigrationJob by Id: {Id}, CorrelationId: {CorrelationId}",
            id, _correlationIdProvider.CorrelationId);

        var job = await base.GetByIdAsync(id, cancellationToken);

        _logger.LogDebug(
            "[SQL SELECT] MigrationJob {Found} for Id: {Id}, CorrelationId: {CorrelationId}",
            job != null ? "found" : "not found", id, _correlationIdProvider.CorrelationId);

        return job;
    }

    public override async Task AddAsync(MigrationJob entity, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "[SQL INSERT] Inserting MigrationJob Id: {Id}, Name: {Name}, CorrelationId: {CorrelationId}",
            entity.Id, entity.Name, _correlationIdProvider.CorrelationId);

        await base.AddAsync(entity, cancellationToken);

        _logger.LogInformation(
            "[SQL INSERT] MigrationJob inserted successfully. Id: {Id}, CorrelationId: {CorrelationId}",
            entity.Id, _correlationIdProvider.CorrelationId);
    }

    public async Task<IReadOnlyList<MigrationJob>> GetByCompanyKeyAsync(
        string companyKey,
        CancellationToken cancellationToken = default)
    {
        _logger.LogDebug(
            "[SQL SELECT] Getting MigrationJobs by CompanyKey: {CompanyKey}, CorrelationId: {CorrelationId}",
            companyKey, _correlationIdProvider.CorrelationId);

        var jobs = await DbSet
            .Where(j => j.CompanyKey == companyKey)
            .ToListAsync(cancellationToken);

        _logger.LogDebug(
            "[SQL SELECT] Found {Count} MigrationJobs for CompanyKey: {CompanyKey}, CorrelationId: {CorrelationId}",
            jobs.Count, companyKey, _correlationIdProvider.CorrelationId);

        return jobs;
    }

    public async Task<IReadOnlyList<MigrationJob>> GetByStatusAsync(
        MigrationJobStatus status,
        CancellationToken cancellationToken = default)
    {
        _logger.LogDebug(
            "[SQL SELECT] Getting MigrationJobs by Status: {Status}, CorrelationId: {CorrelationId}",
            status, _correlationIdProvider.CorrelationId);

        var jobs = await DbSet
            .Where(j => j.Status == status)
            .ToListAsync(cancellationToken);

        _logger.LogDebug(
            "[SQL SELECT] Found {Count} MigrationJobs with Status: {Status}, CorrelationId: {CorrelationId}",
            jobs.Count, status, _correlationIdProvider.CorrelationId);

        return jobs;
    }

    public async Task<MigrationJob?> GetByCorrelationIdAsync(
        string correlationId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogDebug(
            "[SQL SELECT] Getting MigrationJob by CorrelationId: {SearchCorrelationId}, CurrentCorrelationId: {CorrelationId}",
            correlationId, _correlationIdProvider.CorrelationId);

        var job = await DbSet
            .FirstOrDefaultAsync(j => j.CorrelationId == correlationId, cancellationToken);

        _logger.LogDebug(
            "[SQL SELECT] MigrationJob {Found} for CorrelationId: {SearchCorrelationId}",
            job != null ? "found" : "not found", correlationId);

        return job;
    }
}
