
using System;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Egomet.Core.Security.Authentication;
using Egomet.Infrastructure.Common;
using Egomet.Infrastructure.Settings;
using Microsoft.IdentityModel.Tokens;
using Egomet.Core.Security;

namespace Egomet.Infrastructure.Security.Authentication;

/// <summary>
/// Implements JWT access token generation and validation,
/// along with secure refresh token generation, hashing and verification.
/// </summary>
public sealed class JwtTokenService
    : ITokenService
{
    private readonly JwtSecurityTokenHandler jwt;
    private readonly SymmetricSecurityKey signingKey;
    private readonly TokenValidationParameters validationParameters;
    private readonly JwtSettings settings;

    private const int RefreshTokenLength = 50;

    private readonly IRefreshTokenHasher _refreshTokenHasher;

    public JwtTokenService(
        JwtSettings jwtSettings,
        TokenValidationParameters tokenValidationParameters,
        IRefreshTokenHasher refreshTokenHasher)
    {
        ArgumentNullException.ThrowIfNull(jwtSettings);
        ArgumentNullException.ThrowIfNull(validationParameters);

        settings = jwtSettings;
        validationParameters = tokenValidationParameters;

        if (string.IsNullOrWhiteSpace(settings.SigningKey))
            throw new InvalidOperationException(
                "JWT signing key is not configured.");

        if (Encoding.UTF8.GetByteCount(settings.SigningKey) < 32)
            throw new InvalidOperationException(
                "JWT signing key must be at least 32 bytes.");

        signingKey = (SymmetricSecurityKey)
            validationParameters.IssuerSigningKey;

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

        _refreshTokenHasher = refreshTokenHasher;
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

    public ClaimsPrincipal? ReadAccessTokenClaims(string token)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(token);

        if (token.Length > 8192)
            return null;

        try
        {
            var principal = jwt.ValidateToken(
                token,
                validationParameters,
                out var validatedToken
            );

            if (validatedToken is not JwtSecurityToken jwtToken ||
                jwtToken.Header.Alg != SecurityAlgorithms.HmacSha256)
                return null;

            if (string.IsNullOrWhiteSpace(principal.FindFirst(
                    JwtRegisteredClaimNames.Sub)?.Value) ||
                string.IsNullOrWhiteSpace(principal.FindFirst(
                    JwtRegisteredClaimNames.Sid)?.Value) ||
                string.IsNullOrWhiteSpace(principal.FindFirst(
                    ClaimTypes.Role)?.Value))
                return null;

            return principal;
        }
        catch (SecurityTokenException)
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

        return _refreshTokenHasher.Compute(raw);
    }

    public bool VerifyRefreshToken(string raw, string hash)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(raw);
        ArgumentException.ThrowIfNullOrWhiteSpace(hash);

        return _refreshTokenHasher.Verify(
            raw,
            hash
        );
    }

}
