
using System;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Egomet.Core.Security.Authentication;
using Egomet.Infrastructure.Common;
using Egomet.Infrastructure.Settings;
using Microsoft.IdentityModel.Tokens;
using BCrypt.Net;

namespace Egomet.Infrastructure.Security.Authentication;

public sealed class JwtTokenService
    : ITokenService
{
    private readonly JwtSettings settings;
    private readonly SymmetricSecurityKey _signingKey;
    private readonly JwtSecurityTokenHandler _tokenHandler;
    private readonly TokenValidationParameters _validationParameters;

    private const int RefreshTokenLength = 50;

    public JwtTokenService(JwtSettings jwtSettings)
    {
        settings = jwtSettings
            ?? throw new ArgumentNullException(nameof(jwtSettings));

        if (string.IsNullOrWhiteSpace(settings.SigningKey))
            throw new InvalidOperationException(
                "JWT signing key is not configured."
            );

        if (Encoding.UTF8.GetByteCount(settings.SigningKey) < 32)
            throw new InvalidOperationException(
                "JWT signing key must be at least 32 bytes."
            );

        if (string.IsNullOrWhiteSpace(settings.Issuer))
            throw new InvalidOperationException(
                "JWT issuer is not configured."
            );

        if (string.IsNullOrWhiteSpace(settings.Audience))
            throw new InvalidOperationException(
                "JWT audience is not configured."
            );

        if (settings.TokenExpirationMinutes <= 0)
            throw new InvalidOperationException(
                "JWT token expiration must be greater than zero."
            );

        var keyBytes = Encoding.UTF8.GetBytes(settings.SigningKey);

        _signingKey = new SymmetricSecurityKey(keyBytes);

        _tokenHandler = new JwtSecurityTokenHandler
        {
            MapInboundClaims = false
        };

        _validationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = _signingKey,

            ValidateIssuer = true,
            ValidIssuer = settings.Issuer,

            ValidateAudience = true,
            ValidAudience = settings.Audience,

            ValidateLifetime = true,
            RequireExpirationTime = true,
            RequireSignedTokens = true,

            RoleClaimType = "role",

            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],

            ClockSkew = TimeSpan.FromSeconds(30)
        };
    }

    public string GenerateAccessToken(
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
            new(ClaimTypes.Role, role)
        };

        var now = DateTime.UtcNow;

        var expires = now.AddMinutes(settings.TokenExpirationMinutes);

        var credentials = new SigningCredentials(
            key: _signingKey,
            algorithm: SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: settings.Issuer,
            audience: settings.Audience,
            claims: claims,
            notBefore: now,
            expires: expires,
            signingCredentials: credentials);

        return _tokenHandler.WriteToken(token);
    }

    public ClaimsPrincipal? ReadAccessTokenClaims(string token)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(token);

        if (token.Length > 8192)
            return null;

        try
        {
            var principal = _tokenHandler.ValidateToken(
                token,
                _validationParameters,
                out var validatedToken
            );

            if (validatedToken is not JwtSecurityToken jwtToken ||
                jwtToken.Header.Alg != SecurityAlgorithms.HmacSha256)
                return null;

            if (string.IsNullOrWhiteSpace(
                    principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value) ||
                string.IsNullOrWhiteSpace(
                    principal.FindFirst(JwtRegisteredClaimNames.Sid)?.Value) ||
                string.IsNullOrWhiteSpace(
                    principal.FindFirst("role")?.Value))
                return null;

            return principal;
        }
        catch (Exception)
        {
            return null;
        }
    }

    public string GenerateRefreshToken()
    {
        return RandomStringGenerator
            .Generate(length: RefreshTokenLength);
    }

    public string ComputeRefreshTokenHash(string raw)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(raw);

        return BCrypt.Net.BCrypt.HashPassword(raw);
    }

    public bool VerifyRefreshToken(string raw, string hash)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(raw);
        ArgumentException.ThrowIfNullOrWhiteSpace(hash);

        try
        {
            return BCrypt.Net.BCrypt.Verify(raw, hash);
        }
        catch (SaltParseException)
        {
            return false;
        }
    }
}
