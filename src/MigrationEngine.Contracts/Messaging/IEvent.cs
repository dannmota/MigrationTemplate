using MediatR;

namespace MigrationEngine.Contracts.Messaging;

/// <summary>
/// Marker interface for domain events.
/// Events represent something that has happened in the system.
/// Name should end with "_EVENT" (e.g., "MIGRATION_COMPLETED_EVENT").
/// </summary>
public interface IEvent : IMessage, INotification
{
}
