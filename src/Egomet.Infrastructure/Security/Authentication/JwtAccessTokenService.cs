
using System;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Egomet.Application.Abstractions.Authentication;
using Egomet.Infrastructure.Settings;
using Microsoft.IdentityModel.Tokens;

namespace Egomet.Infrastructure.Security.Authentication;

/// <summary>
/// Implements JWT access token generation, validation
/// and claims extraction.
/// </summary>
public sealed class JwtAccessTokenService
    : IAccessTokenService
{
    private readonly JwtSecurityTokenHandler jwt;
    private readonly SymmetricSecurityKey signingKey;
    private readonly JwtSettings settings;

    public JwtAccessTokenService(
        JwtSettings jwtSettings)
    {
        ArgumentNullException.ThrowIfNull(jwtSettings);

        settings = jwtSettings;

        if (string.IsNullOrWhiteSpace(settings.SigningKey))
            throw new InvalidOperationException(
                "JWT signing key is not configured.");

        if (Encoding.UTF8.GetByteCount(settings.SigningKey) < 32)
            throw new InvalidOperationException(
                "JWT signing key must be at least 32 bytes.");

        signingKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(settings.SigningKey));

        if (string.IsNullOrWhiteSpace(settings.Issuer))
            throw new InvalidOperationException(
                "JWT issuer is not configured.");

        if (string.IsNullOrWhiteSpace(settings.Audience))
            throw new InvalidOperationException(
                "JWT audience is not configured.");

        if (settings.TokenExpirationMinutes <= 0)
            throw new InvalidOperationException(
                "JWT token expiration must be greater than zero.");

        jwt = new JwtSecurityTokenHandler
        {
            MapInboundClaims = false
        };
    }

    public string Generate(
        string sessionId,
        string userId,
        string role)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sessionId);
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        ArgumentException.ThrowIfNullOrWhiteSpace(role);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userId),
            new(JwtRegisteredClaimNames.Sid, sessionId),
            new("role", role)
        };

        var now = DateTime.UtcNow;

        var expires = now.AddMinutes(
            settings.TokenExpirationMinutes);

        var credentials = new SigningCredentials(
            key: signingKey,
            algorithm: SecurityAlgorithms.HmacSha256
        );

        var token = new JwtSecurityToken(
            issuer: settings.Issuer,
            audience: settings.Audience,
            claims: claims,
            notBefore: now,
            expires: expires,
            signingCredentials: credentials
        );

        return jwt.WriteToken(token);
    }

}
