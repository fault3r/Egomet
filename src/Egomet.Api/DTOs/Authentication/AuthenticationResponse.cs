using Egomet.Api.DTOs.Users;

namespace Egomet.Api.DTOs.Authentication;

/// <summary>Access and refresh tokens returned after authentication.</summary>
public sealed record AuthenticationResponse(
    string TokenType,
    string SessionId,
    string AccessToken,
    string RefreshToken,
    DateTimeOffset AccessTokenExpiresAt,
    DateTimeOffset RefreshTokenExpiresAt,
    UserResponse User);
