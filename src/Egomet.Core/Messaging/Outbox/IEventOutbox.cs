
using System;
using Egomet.Core.Interfaces;

namespace Egomet.Core.Messaging.Outbox;

/// <summary>
/// Defines operations for managing domain event messages
/// through the transactional outbox pattern.
/// </summary>
public interface IEventOutbox
{
    Task EnqueueAsync(
        IEnumerable<IDomainEvent> events,
        string correlationId,
        CancellationToken cancellationToken
    );

    Task<IEnumerable<EventMessage>> DequeueAsync(
        int count,
        CancellationToken cancellationToken
    );

    Task MarkAsPublishedAsync(
        Guid messageId,
        CancellationToken cancellationToken
    );
}