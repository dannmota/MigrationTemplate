using MediatR;

namespace MigrationEngine.Contracts.Messaging;

/// <summary>
/// Marker interface for commands without a return value.
/// Commands represent intentions to change the system state.
/// Name should end with "_COMMAND" (e.g., "CONFIGURE_MIGRATION_COMMAND").
/// </summary>
public interface ICommand : IMessage, IRequest
{
}

/// <summary>
/// Marker interface for commands with a return value.
/// Commands represent intentions to change the system state.
/// </summary>
/// <typeparam name="TResponse">The type of the response.</typeparam>
public interface ICommand<out TResponse> : IMessage, IRequest<TResponse>
{
}
