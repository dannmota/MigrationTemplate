using MediatR;
using Microsoft.Extensions.Logging;
using MigrationEngine.Contracts.Messaging;
using MigrationEngine.Domain.Common;

namespace MigrationEngine.Application.Behaviors;

/// <summary>
/// MediatR behavior that ensures CorrelationId is propagated through the pipeline.
/// </summary>
/// <typeparam name="TRequest">The request type.</typeparam>
/// <typeparam name="TResponse">The response type.</typeparam>
public class CorrelationIdBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ICorrelationIdProvider _correlationIdProvider;
    private readonly ILogger<CorrelationIdBehavior<TRequest, TResponse>> _logger;

    public CorrelationIdBehavior(
        ICorrelationIdProvider correlationIdProvider,
        ILogger<CorrelationIdBehavior<TRequest, TResponse>> logger)
    {
        _correlationIdProvider = correlationIdProvider;
        _logger = logger;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var correlationId = _correlationIdProvider.CorrelationId;

        // If the request is a message with its own CorrelationId, use that instead
        if (request is IMessage message && !string.IsNullOrEmpty(message.CorrelationId))
        {
            correlationId = message.CorrelationId;
            _correlationIdProvider.SetCorrelationId(correlationId);
        }

        using (_logger.BeginScope(new Dictionary<string, object>
        {
            ["CorrelationId"] = correlationId,
            ["RequestType"] = typeof(TRequest).Name
        }))
        {
            _logger.LogDebug("Handling {RequestType} with CorrelationId: {CorrelationId}",
                typeof(TRequest).Name, correlationId);

            return await next();
        }
    }
}
