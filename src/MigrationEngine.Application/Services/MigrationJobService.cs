using System.Diagnostics;
using Microsoft.Extensions.Logging;
using MigrationEngine.Application.Abstractions;
using MigrationEngine.Contracts.Messaging.Events;
using MigrationEngine.Domain.Common;
using MigrationEngine.Domain.Entities;

namespace MigrationEngine.Application.Services;

/// <summary>
/// Service demonstrating CorrelationId usage across:
/// - Kafka publishing
/// - SQL Insert/Select
/// - NoSQL Insert/Select
/// - Redis Cache
/// - OpenTelemetry Metrics/Tracing
/// </summary>
public class MigrationJobService : IMigrationJobService
{
    private readonly IMigrationJobRepository _sqlRepository;
    private readonly IMigrationJobNoSqlRepository _noSqlRepository;
    private readonly IMigrationJobCacheService _cacheService;
    private readonly IMessageBus _messageBus;
    private readonly IMigrationMetrics _metrics;
    private readonly ICorrelationIdProvider _correlationIdProvider;
    private readonly ILogger<MigrationJobService> _logger;

    public MigrationJobService(
        IMigrationJobRepository sqlRepository,
        IMigrationJobNoSqlRepository noSqlRepository,
        IMigrationJobCacheService cacheService,
        IMessageBus messageBus,
        IMigrationMetrics metrics,
        ICorrelationIdProvider correlationIdProvider,
        ILogger<MigrationJobService> logger)
    {
        _sqlRepository = sqlRepository;
        _noSqlRepository = noSqlRepository;
        _cacheService = cacheService;
        _messageBus = messageBus;
        _metrics = metrics;
        _correlationIdProvider = correlationIdProvider;
        _logger = logger;
    }

    /// <summary>
    /// Creates a new migration job and demonstrates all operations with CorrelationId.
    /// </summary>
    public async Task<MigrationJob> CreateJobAsync(
        string name,
        string sourceSystem,
        string targetSystem,
        string? companyKey = null,
        CancellationToken cancellationToken = default)
    {
        // The CorrelationId is automatically available via ICorrelationIdProvider
        // It was set by the middleware (HTTP) or KafkaConsumerHostedService (Kafka)
        var correlationId = _correlationIdProvider.CorrelationId;

        // Start tracing span for this operation
        using var activity = _metrics.StartActivity("CreateMigrationJob", ActivityKind.Internal);
        using var operationScope = _metrics.BeginOperation("CreateMigrationJob");

        _logger.LogInformation(
            "Creating migration job. Name: {Name}, CorrelationId: {CorrelationId}",
            name, correlationId);

        // 1. Create the entity with the current CorrelationId
        var job = MigrationJob.Create(
            name: name,
            sourceSystem: sourceSystem,
            targetSystem: targetSystem,
            correlationId: correlationId,
            companyKey: companyKey);

        // 2. SQL INSERT - Save to SQL database
        _logger.LogInformation(
            "[SQL] Inserting job to SQL database. JobId: {JobId}, CorrelationId: {CorrelationId}",
            job.Id, correlationId);

        await _sqlRepository.AddAsync(job, cancellationToken);

        // 3. NOSQL INSERT - Save to DynamoDB
        _logger.LogInformation(
            "[NOSQL] Saving job to DynamoDB. JobId: {JobId}, CorrelationId: {CorrelationId}",
            job.Id, correlationId);

        await _noSqlRepository.SaveAsync(job, cancellationToken);

        // 4. REDIS CACHE - Cache the job for fast retrieval
        _logger.LogInformation(
            "[REDIS] Caching job. JobId: {JobId}, CorrelationId: {CorrelationId}",
            job.Id, correlationId);

        await _cacheService.SetAsync(job, cancellationToken: cancellationToken);

        // 5. KAFKA PUBLISH - Publish event to Kafka
        var @event = new MigrationJobCreatedEvent
        {
            Name = MigrationJobCreatedEvent.MessageName,
            CorrelationId = correlationId, // Pass the same CorrelationId
            MigrationJobId = job.Id,
            JobName = job.Name,
            SourceSystem = job.SourceSystem,
            TargetSystem = job.TargetSystem,
            CompanyKey = job.CompanyKey // Inherited from BaseMessage
        };

        _logger.LogInformation(
            "[KAFKA] Publishing MigrationJobCreatedEvent. JobId: {JobId}, CorrelationId: {CorrelationId}",
            job.Id, correlationId);

        await _messageBus.PublishEventAsync(@event, cancellationToken: cancellationToken);

        // 6. METRICS - Record job creation
        _metrics.RecordJobCreated(sourceSystem, targetSystem, companyKey);

        _logger.LogInformation(
            "Migration job created successfully. JobId: {JobId}, CorrelationId: {CorrelationId}",
            job.Id, correlationId);

        return job;
    }

    /// <summary>
    /// Gets a job by ID - tries cache first, then SQL database.
    /// </summary>
    public async Task<MigrationJob?> GetJobFromSqlAsync(
        Guid jobId,
        CancellationToken cancellationToken = default)
    {
        using var operationScope = _metrics.BeginOperation("GetMigrationJob");

        // Try cache first
        var cachedJob = await _cacheService.GetByIdAsync(jobId, cancellationToken);
        if (cachedJob != null)
        {
            _metrics.RecordCacheHit("migration-job");
            _logger.LogDebug(
                "[CACHE HIT] Job found in cache. JobId: {JobId}, CorrelationId: {CorrelationId}",
                jobId, _correlationIdProvider.CorrelationId);
            return cachedJob;
        }

        _metrics.RecordCacheMiss("migration-job");
        _logger.LogDebug(
            "[CACHE MISS] Job not in cache, querying SQL. JobId: {JobId}, CorrelationId: {CorrelationId}",
            jobId, _correlationIdProvider.CorrelationId);

        // Cache miss - get from SQL
        var job = await _sqlRepository.GetByIdAsync(jobId, cancellationToken);

        // Cache the result for next time
        if (job != null)
        {
            await _cacheService.SetAsync(job, cancellationToken: cancellationToken);
        }

        return job;
    }

    /// <summary>
    /// Gets a job by ID from NoSQL database.
    /// </summary>
    public async Task<MigrationJob?> GetJobFromNoSqlAsync(
        Guid jobId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "[NOSQL GET] Getting job from DynamoDB. JobId: {JobId}, CorrelationId: {CorrelationId}",
            jobId, _correlationIdProvider.CorrelationId);

        return await _noSqlRepository.GetByIdAsync(jobId, cancellationToken);
    }

    /// <summary>
    /// Gets jobs by company key from both databases.
    /// </summary>
    public async Task<(IReadOnlyList<MigrationJob> SqlJobs, IReadOnlyList<MigrationJob> NoSqlJobs)> GetJobsByCompanyAsync(
        string companyKey,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Getting jobs by company. CompanyKey: {CompanyKey}, CorrelationId: {CorrelationId}",
            companyKey, _correlationIdProvider.CorrelationId);

        // Execute both queries in parallel
        var sqlTask = _sqlRepository.GetByCompanyKeyAsync(companyKey, cancellationToken);
        var noSqlTask = _noSqlRepository.GetByCompanyKeyAsync(companyKey, cancellationToken);

        await Task.WhenAll(sqlTask, noSqlTask);

        _logger.LogInformation(
            "Found {SqlCount} jobs in SQL and {NoSqlCount} jobs in NoSQL for CompanyKey: {CompanyKey}, CorrelationId: {CorrelationId}",
            sqlTask.Result.Count, noSqlTask.Result.Count, companyKey, _correlationIdProvider.CorrelationId);

        return (sqlTask.Result, noSqlTask.Result);
    }

    /// <summary>
    /// Finds a job by its original CorrelationId.
    /// </summary>
    public async Task<MigrationJob?> FindJobByCorrelationIdAsync(
        string originalCorrelationId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "[SQL SELECT] Finding job by CorrelationId. SearchCorrelationId: {SearchCorrelationId}, CurrentCorrelationId: {CorrelationId}",
            originalCorrelationId, _correlationIdProvider.CorrelationId);

        return await _sqlRepository.GetByCorrelationIdAsync(originalCorrelationId, cancellationToken);
    }
}

/// <summary>
/// Interface for MigrationJobService.
/// </summary>
public interface IMigrationJobService
{
    Task<MigrationJob> CreateJobAsync(
        string name,
        string sourceSystem,
        string targetSystem,
        string? companyKey = null,
        CancellationToken cancellationToken = default);

    Task<MigrationJob?> GetJobFromSqlAsync(Guid jobId, CancellationToken cancellationToken = default);
    Task<MigrationJob?> GetJobFromNoSqlAsync(Guid jobId, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<MigrationJob> SqlJobs, IReadOnlyList<MigrationJob> NoSqlJobs)> GetJobsByCompanyAsync(
        string companyKey, CancellationToken cancellationToken = default);
    Task<MigrationJob?> FindJobByCorrelationIdAsync(string originalCorrelationId, CancellationToken cancellationToken = default);
}
