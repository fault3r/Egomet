using Egomet.Application.Abstractions.Authentication;

namespace Egomet.Infrastructure.Settings;

public sealed class AuthTokenPolicy(
    JwtSettings jwtSettings,
    SessionSettings sessionSettings) : IAuthTokenPolicy
{
    public TimeSpan AccessTokenLifetime
        => TimeSpan.FromMinutes(jwtSettings.TokenExpirationMinutes);

    public TimeSpan RefreshTokenLifetime
        => TimeSpan.FromDays(sessionSettings.RefreshTokenExpirationDays);
}
