using MediatR;
using MigrationEngine.Contracts.Messaging.Commands;

namespace MigrationEngine.Worker.Consumers;

/// <summary>
/// Consumer for AbortMigrationCommand messages.
/// </summary>
public class AbortMigrationConsumer : BaseMessageConsumer<AbortMigrationCommand>
{
    private readonly IMediator _mediator;
    private readonly ILogger<AbortMigrationConsumer> _logger;

    public override string MessageName => AbortMigrationCommand.MessageName;

    public AbortMigrationConsumer(IMediator mediator, ILogger<AbortMigrationConsumer> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    public override async Task HandleAsync(AbortMigrationCommand message, CancellationToken cancellationToken)
    {
        _logger.LogWarning(
            "Processing {MessageName} with CorrelationId: {CorrelationId}, MigrationId: {MigrationId}, AbortedBy: {AbortedBy}",
            message.Name,
            message.CorrelationId,
            message.MigrationId,
            message.AbortedBy);

        var result = await _mediator.Send(message, cancellationToken);

        if (result.Success)
        {
            _logger.LogInformation(
                "Migration {MigrationId} aborted successfully at {AbortedAt}",
                result.MigrationId,
                result.AbortedAt);
        }
        else
        {
            _logger.LogError(
                "Failed to abort migration {MigrationId}: {Message}",
                message.MigrationId,
                result.Message);
        }
    }
}
