using Microsoft.Extensions.Logging;
using MigrationEngine.Application.Abstractions;
using MigrationEngine.Domain.Common;
using MigrationEngine.Domain.Entities;

namespace MigrationEngine.Infrastructure.Cache;

/// <summary>
/// Cache service for MigrationJob entities.
/// Demonstrates Redis caching with CorrelationId logging.
/// </summary>
public class MigrationJobCacheService : Application.Abstractions.IMigrationJobCacheService
{
    private readonly ICacheService _cacheService;
    private readonly ICorrelationIdProvider _correlationIdProvider;
    private readonly ILogger<MigrationJobCacheService> _logger;

    private const string CacheKeyPrefix = "migration-job:";
    private static readonly TimeSpan DefaultExpiration = TimeSpan.FromMinutes(30);

    public MigrationJobCacheService(
        ICacheService cacheService,
        ICorrelationIdProvider correlationIdProvider,
        ILogger<MigrationJobCacheService> logger)
    {
        _cacheService = cacheService;
        _correlationIdProvider = correlationIdProvider;
        _logger = logger;
    }

    /// <summary>
    /// Gets a MigrationJob from cache by ID.
    /// </summary>
    public async Task<MigrationJob?> GetByIdAsync(Guid jobId, CancellationToken cancellationToken = default)
    {
        var cacheKey = GetCacheKey(jobId);

        _logger.LogDebug(
            "[REDIS GET] Getting MigrationJob from cache. Key: {CacheKey}, CorrelationId: {CorrelationId}",
            cacheKey, _correlationIdProvider.CorrelationId);

        var cachedJob = await _cacheService.GetAsync<MigrationJob>(cacheKey, cancellationToken);

        if (cachedJob != null)
        {
            _logger.LogDebug(
                "[REDIS HIT] MigrationJob found in cache. JobId: {JobId}, CorrelationId: {CorrelationId}",
                jobId, _correlationIdProvider.CorrelationId);
        }
        else
        {
            _logger.LogDebug(
                "[REDIS MISS] MigrationJob not found in cache. JobId: {JobId}, CorrelationId: {CorrelationId}",
                jobId, _correlationIdProvider.CorrelationId);
        }

        return cachedJob;
    }

    /// <summary>
    /// Sets a MigrationJob in cache.
    /// </summary>
    public async Task SetAsync(MigrationJob job, TimeSpan? expiration = null, CancellationToken cancellationToken = default)
    {
        var cacheKey = GetCacheKey(job.Id);
        var expirationTime = expiration ?? DefaultExpiration;

        _logger.LogInformation(
            "[REDIS SET] Caching MigrationJob. JobId: {JobId}, Key: {CacheKey}, Expiration: {Expiration}, CorrelationId: {CorrelationId}",
            job.Id, cacheKey, expirationTime, _correlationIdProvider.CorrelationId);

        await _cacheService.SetAsync(cacheKey, job, expirationTime, cancellationToken);

        _logger.LogDebug(
            "[REDIS SET] MigrationJob cached successfully. JobId: {JobId}, CorrelationId: {CorrelationId}",
            job.Id, _correlationIdProvider.CorrelationId);
    }

    /// <summary>
    /// Gets a MigrationJob from cache or loads it using the factory function.
    /// </summary>
    public async Task<MigrationJob?> GetOrLoadAsync(
        Guid jobId,
        Func<Task<MigrationJob?>> factory,
        TimeSpan? expiration = null,
        CancellationToken cancellationToken = default)
    {
        var cacheKey = GetCacheKey(jobId);

        _logger.LogDebug(
            "[REDIS GET-OR-LOAD] Attempting to get MigrationJob. JobId: {JobId}, CorrelationId: {CorrelationId}",
            jobId, _correlationIdProvider.CorrelationId);

        // Try to get from cache first
        var cachedJob = await _cacheService.GetAsync<MigrationJob>(cacheKey, cancellationToken);

        if (cachedJob != null)
        {
            _logger.LogDebug(
                "[REDIS HIT] MigrationJob loaded from cache. JobId: {JobId}, CorrelationId: {CorrelationId}",
                jobId, _correlationIdProvider.CorrelationId);
            return cachedJob;
        }

        // Cache miss - load from source
        _logger.LogDebug(
            "[REDIS MISS] Loading MigrationJob from source. JobId: {JobId}, CorrelationId: {CorrelationId}",
            jobId, _correlationIdProvider.CorrelationId);

        var job = await factory();

        if (job != null)
        {
            await SetAsync(job, expiration, cancellationToken);
        }

        return job;
    }

    /// <summary>
    /// Removes a MigrationJob from cache.
    /// </summary>
    public async Task RemoveAsync(Guid jobId, CancellationToken cancellationToken = default)
    {
        var cacheKey = GetCacheKey(jobId);

        _logger.LogInformation(
            "[REDIS DEL] Removing MigrationJob from cache. JobId: {JobId}, Key: {CacheKey}, CorrelationId: {CorrelationId}",
            jobId, cacheKey, _correlationIdProvider.CorrelationId);

        await _cacheService.RemoveAsync(cacheKey, cancellationToken);
    }

    /// <summary>
    /// Invalidates cache when job status changes.
    /// </summary>
    public async Task InvalidateOnStatusChangeAsync(Guid jobId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "[REDIS INVALIDATE] Job status changed, invalidating cache. JobId: {JobId}, CorrelationId: {CorrelationId}",
            jobId, _correlationIdProvider.CorrelationId);

        await RemoveAsync(jobId, cancellationToken);
    }

    private static string GetCacheKey(Guid jobId) => $"{CacheKeyPrefix}{jobId}";
}

