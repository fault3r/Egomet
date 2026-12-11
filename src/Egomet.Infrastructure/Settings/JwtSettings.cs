
using System;

namespace Egomet.Infrastructure.Settings;

/// <summary>
/// Defines JWT authentication configuration settings,
/// including issuer, audience, signing key, and token expiration.
/// </summary>
public sealed class JwtSettings
{
    public required string Issuer { get; init; }
    public required string Audience { get; init; }
    public required string SigningKey { get; init; }
    public int TokenExpirationMinutes { get; init; }
}
