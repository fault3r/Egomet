
using System;

namespace Egomet.Core.Security.Authentication;

/// <summary>
/// Represents an authentication session containing refresh token,
/// device, and user information.
/// </summary>
public sealed class SessionData
{
    public required string RefreshTokenHash { get; set; }
    public DateTimeOffset RefreshTokenExpiresAt { get; set; }

    public required string SessionId { get; set; }
    public DateTimeOffset Timestamp { get; set; }
    public DateTimeOffset LastAccessedAt { get; set; }

    public required string DeviceId { get; set; }
    public required string IpAddress { get; set; }

    public required string UserId { get; set; }
    public required string Email { get; set; }
    public required string FullName { get; set; }
    public required string Role { get; set; }
    public required string Status { get; set; }
}
