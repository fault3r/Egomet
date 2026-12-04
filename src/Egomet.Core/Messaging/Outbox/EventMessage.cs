
using System;

namespace Egomet.Core.Messaging.Outbox;

public sealed class EventMessage
{
    public Guid Id { get; set; }
    public string Type { get; set; }
    public string Payload { get; set; }
    public DateTimeOffset Timestamp { get; set; }
    public bool Published { get; set; } = false;
    public DateTimeOffset PublishedAt { get; set; } = default;
    public string CorrelationId { get; set; }

    public EventMessage(
        Guid id,
        string type,
        string payload,
        DateTimeOffset timestamp,
        string correlationId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(type);
        ArgumentException.ThrowIfNullOrWhiteSpace(payload);
        ArgumentException.ThrowIfNullOrWhiteSpace(correlationId);

        Id = id;
        Type = type;
        Payload = payload;
        Timestamp = timestamp;
        CorrelationId = correlationId;
    }

    public void MarkAsPublished()
    {
        Published = true;
        PublishedAt = DateTimeOffset.UtcNow;
    }
}