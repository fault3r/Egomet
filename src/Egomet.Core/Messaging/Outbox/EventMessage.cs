
using System;

namespace Egomet.Core.Messaging.Outbox;

/// <summary>
/// Represents a domain event message
/// tracked by the outbox pattern.
/// </summary>
public sealed class EventMessage
{
    public Guid Id { get; init; }
    public string Type { get; init; }
    public string Payload { get; init; }
    public DateTimeOffset Timestamp { get; init; }
    public bool Published { get; private set; }
    public DateTimeOffset? PublishedAt { get; private set; }
    public string CorrelationId { get; init; }

    public EventMessage(
        Guid id,
        string type,
        string payload,
        DateTimeOffset timestamp,
        string correlationId)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(id, Guid.Empty);
        ArgumentException.ThrowIfNullOrWhiteSpace(type);
        ArgumentException.ThrowIfNullOrWhiteSpace(payload);
        ArgumentOutOfRangeException.ThrowIfEqual(timestamp, default);
        ArgumentException.ThrowIfNullOrWhiteSpace(correlationId);

        Id = id;
        Type = type;
        Payload = payload;
        Timestamp = timestamp;
        Published = false;
        PublishedAt = default;
        CorrelationId = correlationId;
    }

    public void MarkAsPublished()
    {
        Published = true;
        PublishedAt = DateTimeOffset.UtcNow;
    }

    #region ⤚EFCore
    private EventMessage()
    {
        Type = null!;
        Payload = null!;
        CorrelationId = null!;
    }
    #endregion
}