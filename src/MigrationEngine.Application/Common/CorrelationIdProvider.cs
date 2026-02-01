using MigrationEngine.Domain.Common;

namespace MigrationEngine.Application.Common;

/// <summary>
/// Scoped implementation of ICorrelationIdProvider.
/// The CorrelationId is set by middleware/consumer and propagated through the request scope.
/// </summary>
public class CorrelationIdProvider : ICorrelationIdProvider
{
    private string? _correlationId;

    public string CorrelationId => _correlationId ?? Guid.NewGuid().ToString();

    public void SetCorrelationId(string correlationId)
    {
        _correlationId = correlationId;
    }
}
