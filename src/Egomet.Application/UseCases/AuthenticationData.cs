namespace Egomet.Application.UseCases;

public sealed record AuthenticationData(
    string SessionId,
    string AccessToken,
    string RefreshToken,
    DateTimeOffset AccessTokenExpiresAt,
    DateTimeOffset RefreshTokenExpiresAt,
    UserData User);
