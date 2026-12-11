
using System;
using Egomet.Core.Security.Authentication;
using Egomet.Infrastructure.Persistence.Contexts;
using Egomet.Infrastructure.Settings;
using Microsoft.EntityFrameworkCore;

namespace Egomet.Infrastructure.Security.Authentication;

/// <summary>
/// Implements authentication session management using PostgreSQL,
/// including session creation, retrieval, updating, expiration,
/// and invalidation while enforcing per-user session limits.
/// </summary>
public sealed class PostgresSessionService
    : ISessionService
{
    private readonly IDatabaseContext _dbContext;

    private readonly SessionSettings settings;

    public PostgresSessionService(
        IDatabaseContext dbContext,
        SessionSettings sessionSettings)
    {
        ArgumentNullException.ThrowIfNull(sessionSettings);

        _dbContext = dbContext;
        settings = sessionSettings;

        if (settings.MaxSessionsPerUser <= 0)
            throw new InvalidOperationException(
                "MaxSessionsPerUser must be greater than zero.");
    }

    public async Task CreateAsync(
        SessionData session,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(session);

        if (session.RefreshTokenExpiresAt <= DateTimeOffset.UtcNow)
            throw new ArgumentException(
                "Session has already expired.", nameof(session));

        var now = DateTimeOffset.UtcNow;

        // Find expired sessions.
        var expiredSessions = await _dbContext.Sessions
            .Where(x => x.UserId == session.UserId &&
                        x.RefreshTokenExpiresAt <= now)
            .ToListAsync(cancellationToken);

        _dbContext.Sessions.RemoveRange(expiredSessions);

        // Get active sessions.
        var activeSessions = await _dbContext.Sessions
            .Where(x => x.UserId == session.UserId &&
                        x.RefreshTokenExpiresAt > now)
            .OrderBy(x => x.LastAccessedAt)
            .ToListAsync(cancellationToken);

        // Enforce session limit.
        while (activeSessions.Count >= settings.MaxSessionsPerUser)
        {
            _dbContext.Sessions.Remove(activeSessions[0]);
            activeSessions.RemoveAt(0);
        }

        await _dbContext.Sessions.AddAsync(session, cancellationToken);

        await _dbContext.SaveChangesAsync(cancellationToken);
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
            return;

        existingSession.RefreshTokenHash = session.RefreshTokenHash;
        existingSession.RefreshTokenExpiresAt =
            session.RefreshTokenExpiresAt;
        existingSession.LastAccessedAt = session.LastAccessedAt;

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task InvalidateAsync(
        string sessionId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sessionId);

        var session = await _dbContext.Sessions
            .FirstOrDefaultAsync(
                x => x.SessionId == sessionId,
                cancellationToken);

        if (session is null)
            return;

        _dbContext.Sessions.Remove(session);

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task InvalidateAllAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);

        var sessions = await _dbContext.Sessions
            .Where(x => x.UserId == userId)
            .ToListAsync(cancellationToken);

        if (sessions.Count == 0)
            return;

        _dbContext.Sessions.RemoveRange(sessions);

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
