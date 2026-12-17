
using System;

namespace Egomet.Infrastructure.Settings;

/// <summary>
/// Defines authentication session configuration settings,
/// including the maximum number of active sessions per user.
/// </summary>
public sealed class SessionSettings
{
    public int MaxSessionsPerUser { get; init; }
    public int RefreshTokenExpirationDays { get; init; } = 30;
}
