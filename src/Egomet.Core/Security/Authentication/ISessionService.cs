
using System;

namespace Egomet.Core.Security.Authentication;

/// <summary>
/// Defines operations for managing user authentication sessions,
/// including creation, retrieval, existence checks, updating and invalidation.
/// </summary>
public interface ISessionService
{
    Task CreateAsync(
        SessionData session,
        CancellationToken cancellationToken
    );

    Task<SessionData?> GetAsync(
        string sessionId,
        CancellationToken cancellationToken
    );

    Task<bool> ExistsAsync(
        string sessionId,
        CancellationToken cancellationToken
    );

    Task UpdateAsync(
        SessionData session,
        CancellationToken cancellationToken
    );

    Task InvalidateAsync(
        string sessionId,
        CancellationToken cancellationToken
    );
    
    Task InvalidateAllAsync(
        string userId,
        CancellationToken cancellationToken
    );
}
