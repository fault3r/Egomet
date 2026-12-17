using Egomet.Core.Interfaces;

namespace Egomet.Application.Abstractions;

public interface IEventOutbox
{
    Task EnqueueAsync(
        IEnumerable<IDomainEvent> events,
        string correlationId,
        CancellationToken cancellationToken);
}
