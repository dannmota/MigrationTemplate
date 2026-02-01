using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using MigrationEngine.Domain.Common;

namespace MigrationEngine.Infrastructure.Correlation;

/// <summary>
/// ASP.NET Core middleware that extracts or generates CorrelationId from requests.
/// </summary>
public class CorrelationIdMiddleware
{
    private const string CorrelationIdHeader = "X-Correlation-Id";

    private readonly RequestDelegate _next;
    private readonly ILogger<CorrelationIdMiddleware> _logger;

    public CorrelationIdMiddleware(RequestDelegate next, ILogger<CorrelationIdMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, ICorrelationIdProvider correlationIdProvider)
    {
        var correlationId = GetOrCreateCorrelationId(context);

        // Set in AsyncLocal for background tasks
        CorrelationIdAccessor.CorrelationId = correlationId;

        // Set in scoped provider for DI-resolved services
        correlationIdProvider.SetCorrelationId(correlationId);

        // Add to response headers
        context.Response.OnStarting(() =>
        {
            context.Response.Headers.TryAdd(CorrelationIdHeader, correlationId);
            return Task.CompletedTask;
        });

        using (_logger.BeginScope(new Dictionary<string, object>
        {
            ["CorrelationId"] = correlationId
        }))
        {
            await _next(context);
        }
    }

    private static string GetOrCreateCorrelationId(HttpContext context)
    {
        if (context.Request.Headers.TryGetValue(CorrelationIdHeader, out var correlationId)
            && !string.IsNullOrWhiteSpace(correlationId))
        {
            return correlationId.ToString();
        }

        return Guid.NewGuid().ToString();
    }
}
