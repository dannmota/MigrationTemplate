using MediatR;
using MigrationEngine.Contracts.Messaging.Commands;

namespace MigrationEngine.Worker.Consumers;

// =============================================================================
// SAMPLE CONSUMER - Use this as a template for creating new message consumers
// =============================================================================
//
// Consumers handle incoming messages from Kafka topics. They should:
// - Extend BaseMessageConsumer<TMessage>
// - Define MessageName matching the message's Name property
// - Delegate complex business logic to MediatR handlers
// - Be registered in IOC/DependencyInjection.cs
//
// Example usage:
//
// public class ConfigureMigrationConsumer : BaseMessageConsumer<ConfigureMigrationCommand>
// {
//     private readonly IMediator _mediator;
//     private readonly ILogger<ConfigureMigrationConsumer> _logger;
//
//     public override string MessageName => ConfigureMigrationCommand.MessageName;
//
//     public ConfigureMigrationConsumer(IMediator mediator, ILogger<ConfigureMigrationConsumer> logger)
//     {
//         _mediator = mediator;
//         _logger = logger;
//     }
//
//     public override async Task HandleAsync(ConfigureMigrationCommand message, CancellationToken ct)
//     {
//         _logger.LogInformation("Configuring migration {MigrationId}", message.MigrationId);
//         var result = await _mediator.Send(message, ct);
//         // Handle result...
//     }
// }
//
// =============================================================================

/// <summary>
/// Sample consumer demonstrating the pattern. Remove or replace in production.
/// </summary>
public class SampleConsumer : BaseMessageConsumer<SampleCommand>
{
    private readonly IMediator _mediator;
    private readonly ILogger<SampleConsumer> _logger;

    public override string MessageName => SampleCommand.MessageName;

    public SampleConsumer(IMediator mediator, ILogger<SampleConsumer> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    public override async Task HandleAsync(SampleCommand message, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Processing {MessageName} with CorrelationId: {CorrelationId}, Data: {Data}",
            message.Name,
            message.CorrelationId,
            message.Data);

        // Delegate to MediatR handler
        var result = await _mediator.Send(message, cancellationToken);

        _logger.LogInformation(
            "Message {MessageName} processed with result: Success={Success}, Message={Message}",
            message.Name,
            result.Success,
            result.Message);
    }
}
