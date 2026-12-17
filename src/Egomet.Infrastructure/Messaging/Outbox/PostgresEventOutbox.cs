
using System;
using System.Text.Json;
using Egomet.Application.Abstractions;
using Egomet.Core.Interfaces;
using Egomet.Infrastructure.Persistence.Contexts;
using Egomet.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace Egomet.Infrastructure.Messaging.Outbox;

/// <summary>
/// Implements the transactional outbox pattern using PostgreSQL
/// to enqueue, retrieve and track domain event messages.
/// </summary>
public sealed class PostgresEventOutbox(
    IDatabaseContext dbContext
) : IEventOutbox
{
    private readonly IDatabaseContext _dbContext = dbContext;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public async Task EnqueueAsync(
        IEnumerable<IDomainEvent> events,
        string correlationId,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(events);
        ArgumentException.ThrowIfNullOrWhiteSpace(correlationId);

        var messages = events.Select(domainEvent =>
        {
            ArgumentNullException.ThrowIfNull(domainEvent);

            var eventType = domainEvent.GetType();

            return new EventMessage(
                id: Guid.NewGuid(),
                type: eventType.AssemblyQualifiedName
                    ?? throw new InvalidOperationException(
                        $"Could not resolve type name for {eventType.Name}."),
                payload: JsonSerializer.Serialize(
                    domainEvent, eventType, JsonOptions),
                timestamp: DateTimeOffset.UtcNow,
                correlationId: correlationId
            );
        });

        await _dbContext.Events
            .AddRangeAsync(messages, cancellationToken);
    }

    public async Task<IEnumerable<EventMessage>> DequeueAsync(
        int count = 5,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);

        return await _dbContext.Events
            .AsNoTracking()
            .Where(p => !p.Published)
            .OrderBy(p => p.Timestamp)
            .ThenBy(p => p.Id)
            .Take(count)
            .ToListAsync(cancellationToken);
    }

    public async Task MarkAsPublishedAsync(
        Guid messageId,
        CancellationToken cancellationToken = default)
    {
        var message = await _dbContext.Events.FirstOrDefaultAsync(
            p => p.Id == messageId,
            cancellationToken
        ) ?? throw new InvalidOperationException(
            $"Outbox message with ID '{messageId}' was not found.");

        message.MarkAsPublished();

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
