
using System;
using System.Data;
using Egomet.Core.Security.Authentication;
using Egomet.Infrastructure.Persistence.Contexts;
using Egomet.Infrastructure.Settings;
using Microsoft.EntityFrameworkCore;

namespace Egomet.Infrastructure.Security.Authentication;

public sealed class PostgresSessionService(
    IDatabaseContext dbContext,
    SessionSettings settings
) : ISessionService
{
    private readonly IDatabaseContext _dbContext = dbContext
        ?? throw new ArgumentNullException(nameof(dbContext));

    private readonly SessionSettings _settings = settings
        ?? throw new ArgumentNullException(nameof(settings));

    public async Task CreateAsync(
        SessionData session,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(session);

        if (session.RefreshTokenExpiresAt <= DateTimeOffset.UtcNow)
            throw new ArgumentException("Session has already expired.", nameof(session));

        await using var transaction =
            await _dbContext.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken
            );

        // Remove expired sessions belonging to this user.
        await _dbContext.Sessions
            .Where(x => x.UserId == session.UserId &&
                x.RefreshTokenExpiresAt <= DateTimeOffset.UtcNow)
            .ExecuteDeleteAsync(cancellationToken);

        var activeSessions = await _dbContext.Sessions
            .Where(x => x.UserId == session.UserId &&
                x.RefreshTokenExpiresAt > DateTimeOffset.UtcNow)
            .OrderBy(x => x.LastAccessedAt)
            .ToListAsync(cancellationToken);

        if (_settings.MaxSessionsPerUser <= 0)
            throw new InvalidOperationException(
                "MaxSessionsPerUser must be greater than zero.");

        // Remove oldest sessions until there is room for the new one.
        while (activeSessions.Count >= _settings.MaxSessionsPerUser)
        {
            var oldestSession = activeSessions[0];

            _dbContext.Sessions.Remove(oldestSession);
            activeSessions.RemoveAt(0);
        }

        await _dbContext.Sessions.AddAsync(session, cancellationToken);

        await _dbContext.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);
    }

    public async Task<bool> ExistsAsync(
        string sessionId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sessionId);

        return await _dbContext.Sessions
            .AnyAsync(
                x => x.SessionId == sessionId &&
                     x.RefreshTokenExpiresAt > DateTimeOffset.UtcNow,
                cancellationToken);
    }

    public async Task<SessionData?> GetAsync(
        string sessionId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sessionId);

        return await _dbContext.Sessions
            .FirstOrDefaultAsync(
                x => x.SessionId == sessionId &&
                     x.RefreshTokenExpiresAt > DateTimeOffset.UtcNow,
                cancellationToken);
    }

    public async Task UpdateAsync(
        SessionData session,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(session);

        var existingSession = await _dbContext.Sessions
            .FirstOrDefaultAsync(
                x => x.SessionId == session.SessionId,
                cancellationToken);

        if (existingSession is null)
        {
            await _dbContext.Sessions.AddAsync(
                session,
                cancellationToken);
        }
        else
        {
            existingSession.RefreshTokenHash = session.RefreshTokenHash;
            existingSession.RefreshTokenExpiresAt =
                session.RefreshTokenExpiresAt;

            existingSession.LastAccessedAt = session.LastAccessedAt;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task InvalidateAsync(
        string sessionId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sessionId);

        await _dbContext.Sessions
            .Where(x => x.SessionId == sessionId)
            .ExecuteDeleteAsync(cancellationToken);
    }

    public async Task InvalidateAllAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);

        await _dbContext.Sessions
            .Where(x => x.UserId == userId)
            .ExecuteDeleteAsync(cancellationToken);
    }
}
