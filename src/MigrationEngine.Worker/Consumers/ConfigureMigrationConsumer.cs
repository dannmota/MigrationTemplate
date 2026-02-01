using MediatR;
using MigrationEngine.Contracts.Messaging.Commands;
using MigrationEngine.Domain.Common;

namespace MigrationEngine.Worker.Consumers;

/// <summary>
/// Consumer for ConfigureMigrationCommand messages.
/// </summary>
public class ConfigureMigrationConsumer : BaseMessageConsumer<ConfigureMigrationCommand>
{
    private readonly IMediator _mediator;
    private readonly ICorrelationIdProvider _correlationIdProvider;
    private readonly ILogger<ConfigureMigrationConsumer> _logger;

    public override string MessageName => ConfigureMigrationCommand.MessageName;

    public ConfigureMigrationConsumer(
        IMediator mediator,
        ICorrelationIdProvider correlationIdProvider,
        ILogger<ConfigureMigrationConsumer> logger)
    {
        _mediator = mediator;
        _correlationIdProvider = correlationIdProvider;
        _logger = logger;
    }

    public override async Task HandleAsync(ConfigureMigrationCommand message, CancellationToken cancellationToken)
    {
        // O CorrelationId pode ser obtido de duas formas:
        // 1. Diretamente da mensagem: message.CorrelationId
        // 2. Via provider injetado: _correlationIdProvider.CorrelationId
        // Ambos terão o mesmo valor pois o KafkaConsumerHostedService já configurou o provider

        _logger.LogInformation(
            "Processing {MessageName} with CorrelationId: {CorrelationId}, MigrationId: {MigrationId}",
            message.Name,
            _correlationIdProvider.CorrelationId,
            message.MigrationId);

        var result = await _mediator.Send(message, cancellationToken);

        _logger.LogInformation(
            "Message {MessageName} processed: Success={Success}, Message={Message}",
            message.Name,
            result.Success,
            result.Message);
    }
}
