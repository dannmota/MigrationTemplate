using Microsoft.Extensions.Logging;
using MigrationEngine.Application.Abstractions;
using MigrationEngine.Domain.Common;
using MigrationEngine.Domain.Entities;
using MigrationEngine.Infrastructure.Persistence.Context;

namespace MigrationEngine.Infrastructure.Persistence.Repositories;

/// <summary>
/// NoSQL (DynamoDB) repository implementation for MigrationJob.
/// Demonstrates CorrelationId usage in logging for NoSQL operations.
/// </summary>
public class MigrationJobNoSqlRepository : IMigrationJobNoSqlRepository
{
    private readonly IDynamoContext _dynamoContext;
    private readonly ICorrelationIdProvider _correlationIdProvider;
    private readonly ILogger<MigrationJobNoSqlRepository> _logger;

    public MigrationJobNoSqlRepository(
        IDynamoContext dynamoContext,
        ICorrelationIdProvider correlationIdProvider,
        ILogger<MigrationJobNoSqlRepository> logger)
    {
        _dynamoContext = dynamoContext;
        _correlationIdProvider = correlationIdProvider;
        _logger = logger;
    }

    public async Task<MigrationJob?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug(
            "[NOSQL GET] Getting MigrationJob by Id: {Id}, CorrelationId: {CorrelationId}",
            id, _correlationIdProvider.CorrelationId);

        var job = await _dynamoContext.GetItemAsync<MigrationJob>(
            partitionKey: id.ToString(),
            cancellationToken: cancellationToken);

        _logger.LogDebug(
            "[NOSQL GET] MigrationJob {Found} for Id: {Id}, CorrelationId: {CorrelationId}",
            job != null ? "found" : "not found", id, _correlationIdProvider.CorrelationId);

        return job;
    }

    public async Task<IReadOnlyList<MigrationJob>> GetByCompanyKeyAsync(
        string companyKey,
        CancellationToken cancellationToken = default)
    {
        _logger.LogDebug(
            "[NOSQL QUERY] Querying MigrationJobs by CompanyKey: {CompanyKey}, CorrelationId: {CorrelationId}",
            companyKey, _correlationIdProvider.CorrelationId);

        var jobs = await _dynamoContext.QueryAsync<MigrationJob>(
            partitionKey: companyKey,
            cancellationToken: cancellationToken);

        _logger.LogDebug(
            "[NOSQL QUERY] Found {Count} MigrationJobs for CompanyKey: {CompanyKey}, CorrelationId: {CorrelationId}",
            jobs.Count, companyKey, _correlationIdProvider.CorrelationId);

        return jobs;
    }

    public async Task SaveAsync(MigrationJob job, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "[NOSQL PUT] Saving MigrationJob Id: {Id}, Name: {Name}, CorrelationId: {CorrelationId}",
            job.Id, job.Name, _correlationIdProvider.CorrelationId);

        await _dynamoContext.PutItemAsync(job, cancellationToken);

        _logger.LogInformation(
            "[NOSQL PUT] MigrationJob saved successfully. Id: {Id}, CorrelationId: {CorrelationId}",
            job.Id, _correlationIdProvider.CorrelationId);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "[NOSQL DELETE] Deleting MigrationJob Id: {Id}, CorrelationId: {CorrelationId}",
            id, _correlationIdProvider.CorrelationId);

        await _dynamoContext.DeleteItemAsync(
            partitionKey: id.ToString(),
            cancellationToken: cancellationToken);

        _logger.LogInformation(
            "[NOSQL DELETE] MigrationJob deleted. Id: {Id}, CorrelationId: {CorrelationId}",
            id, _correlationIdProvider.CorrelationId);
    }
}
