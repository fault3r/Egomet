
using System;
using System.Globalization;
using System.Security.Claims;
using System.Text;
using Egomet.Core.Security.Authentication;
using Egomet.Infrastructure.Settings;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;

namespace Egomet.Infrastructure.Security.Authentication;

public sealed class JwtTokenService
    : ITokenService
{
    private readonly JwtSettings _settings;
    private readonly SymmetricSecurityKey _signingKey;
    private readonly JwtSecurityTokenHandler _tokenHandler;

    public JwtTokenService(IOptions<JwtSettings> options)
    {
        ArgumentNullException.ThrowIfNull(options);

        _settings = options.Value;

        if (string.IsNullOrWhiteSpace(_settings.Issuer))
            throw new InvalidOperationException("JWT issuer is missing.");

        if (string.IsNullOrWhiteSpace(_settings.Audience))
            throw new InvalidOperationException("JWT audience is missing.");

        if (string.IsNullOrWhiteSpace(_settings.SigningKey))
            throw new InvalidOperationException("JWT signing key is missing.");

        if (Encoding.UTF8.GetByteCount(_settings.SigningKey) < 32)
            throw new InvalidOperationException(
                "JWT signing key must be at least 32 bytes for HS256.");

        if (_settings.AccessTokenExpirationMinutes <= 0)
            throw new InvalidOperationException(
                "JWT expiration must be greater than zero.");

        _signingKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_settings.SigningKey));

        _tokenHandler = new JwtSecurityTokenHandler
        {
            MapInboundClaims = false
        };
    }

    public string GenerateAccessToken(string sessionId, string userId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sessionId);
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);

        var now = DateTime.UtcNow;
        var expires = now.AddMinutes(
            _settings.AccessTokenExpirationMinutes);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userId),
            new("sid", sessionId),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(
                JwtRegisteredClaimNames.Iat,
                new DateTimeOffset(now).ToUnixTimeSeconds()
                    .ToString(CultureInfo.InvariantCulture),
                ClaimValueTypes.Integer64)
        };

        var credentials = new SigningCredentials(
            _signingKey,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            notBefore: now,
            expires: expires,
            signingCredentials: credentials);

        return _tokenHandler.WriteToken(token);
    }

    public ClaimsPrincipal? ReadAccessTokenClaims(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
            return null;

        var validationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = _signingKey,

            ValidateIssuer = true,
            ValidIssuer = _settings.Issuer,

            ValidateAudience = true,
            ValidAudience = _settings.Audience,

            ValidateLifetime = true,
            RequireExpirationTime = true,
            RequireSignedTokens = true,

            ValidAlgorithms =
            [
                SecurityAlgorithms.HmacSha256
            ],

            ClockSkew = TimeSpan.FromSeconds(30)
        };

        try
        {
            var principal = _tokenHandler.ValidateToken(
                token,
                validationParameters,
                out var validatedToken);

            if (validatedToken is not JwtSecurityToken jwtToken ||
                jwtToken.Header.Alg != SecurityAlgorithms.HmacSha256)
            {
                return null;
            }

            return principal;
        }
        catch (SecurityTokenException)
        {
            return null;
        }
        catch (ArgumentException)
        {
            return null;
        }
    }

    public string GenerateRefreshToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(64);

        return Convert.ToBase64String(bytes)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
    }

    public string ComputeRefreshTokenHash(string raw)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(raw);

        var bytes = Encoding.UTF8.GetBytes(raw);

        var hash = SHA256.HashData(bytes);

        return Convert.ToHexString(hash);
    }

    public bool VerifyRefreshToken(string raw, string hash)
    {
        if (string.IsNullOrWhiteSpace(raw) ||
            string.IsNullOrWhiteSpace(hash))
        {
            return false;
        }

        try
        {
            var expectedHash = Convert.FromHexString(hash);

            if (expectedHash.Length != 32)
                return false;

            var actualHash = SHA256.HashData(
                Encoding.UTF8.GetBytes(raw));

            return CryptographicOperations.FixedTimeEquals(
                actualHash,
                expectedHash);
        }
        catch (FormatException)
        {
            return false;
        }
    }

}
