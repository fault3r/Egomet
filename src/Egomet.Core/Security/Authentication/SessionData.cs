
using System;

namespace Egomet.Core.Security.Authentication;

public sealed class SessionData
{
    public required string RefreshTokenHash { get; set; }
    public DateTimeOffset RefreshTokenExpiresAt { get; set; }

    public required string SessionId { get; init; }
    public DateTimeOffset Timestamp { get; init; }
    public DateTimeOffset LastAccessedAt { get; set; }

    public required string DeviceId { get; init; }
    public required string IpAddress { get; init; }

    public required string UserId { get; init; }
    public required string Email { get; init; }
    public required string FullName { get; init; }
    public required string Role { get; init; }
    public required string Status { get; init; }
}
