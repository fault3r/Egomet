
using System;

namespace Egomet.Core.Interfaces;

/// <summary>
/// Defines a domain event with a unique identifier
/// and occurrence timestamp.
/// </summary>
public interface IDomainEvent
{
    Guid EventId { get; }
    DateTimeOffset OccurredOn { get; }
}