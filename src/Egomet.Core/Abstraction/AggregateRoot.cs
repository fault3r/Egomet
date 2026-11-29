
using System;
using Egomet.Core.Interfaces;

namespace Egomet.Core.Abstraction;

public abstract class AggregateRoot<T, TId>
    : Entity<T, TId>, IAggregateRoot<TId>
    where T : AggregateRoot<T, TId>
{
    protected AggregateRoot(TId id)
        : base(id) { }

    private readonly List<IDomainEvent> events
        = [];

    public IReadOnlyCollection<IDomainEvent> Events
        => [.. events];

    protected void RaiseEvent(
        IDomainEvent @event)
    {
        ArgumentNullException.ThrowIfNull(@event);

        events.Add(@event);
    }

    public void ClearEvents()
        => events.Clear();

    public override string ToString()
        => $"{GetType().Name}:{base.ToString()}";
}

