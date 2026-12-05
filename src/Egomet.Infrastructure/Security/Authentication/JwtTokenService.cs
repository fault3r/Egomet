//should update

using System;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Egomet.Core.Security.Authentication;
using Egomet.Infrastructure.Common;
using Egomet.Infrastructure.Settings;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Egomet.Infrastructure.Security.Authentication;

public sealed class JwtTokenService : ITokenService
{
    private readonly JwtSettings _settings;
    private readonly SymmetricSecurityKey _signingKey;
    private readonly JwtSecurityTokenHandler _tokenHandler;
    private readonly TokenValidationParameters _validationParameters;

    private const int RefreshTokenLength = 50;

    public JwtTokenService(IOptions<JwtSettings> options)
    {
        ArgumentNullException.ThrowIfNull(options);

        _settings = options.Value
            ?? throw new InvalidOperationException(
                "JWT settings are not configured.");

        if (string.IsNullOrWhiteSpace(_settings.Issuer))
            throw new InvalidOperationException(
                "JWT issuer is missing.");

        if (string.IsNullOrWhiteSpace(_settings.Audience))
            throw new InvalidOperationException(
                "JWT audience is missing.");

        if (string.IsNullOrWhiteSpace(_settings.SigningKey))
            throw new InvalidOperationException(
                "JWT signing key is missing.");

        var keyBytes = Encoding.UTF8.GetBytes(_settings.SigningKey);
        if (keyBytes.Length < 32)
            throw new InvalidOperationException(
                "JWT signing key must be at least 32 bytes for HS256.");

        if (_settings.AccessTokenExpirationMinutes <= 0)
            throw new InvalidOperationException(
                "JWT expiration must be greater than zero.");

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
            ValidIssuer = _settings.Issuer,

            ValidateAudience = true,
            ValidAudience = _settings.Audience,

            ValidateLifetime = true,
            RequireExpirationTime = true,
            RequireSignedTokens = true,

            RoleClaimType = ClaimTypes.Role,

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

        var now = DateTime.UtcNow;
        var expires = now.AddMinutes(
            _settings.AccessTokenExpirationMinutes);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userId),
            new(JwtRegisteredClaimNames.Sid, sessionId),
            new(ClaimTypes.Role, role),

            new(
                JwtRegisteredClaimNames.Jti,
                Guid.NewGuid().ToString()),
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
        ArgumentException.ThrowIfNullOrWhiteSpace(token);

        if (token.Length > 8192)
            return null;

        try
        {
            var principal = _tokenHandler.ValidateToken(
                token,
                _validationParameters,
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
        catch (FormatException)
        {
            return null;
        }
    }

    public string GenerateRefreshToken()
    {
        return RandomStringGenerator.Generate(
            length: RefreshTokenLength);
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
        catch (BCrypt.Net.SaltParseException)
        {
            return false;
        }
    }
}
