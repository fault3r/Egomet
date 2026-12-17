using Egomet.Api.DTOs.Authentication;
using Egomet.Api.DTOs.Users;
using Egomet.Application.UseCases;

namespace Egomet.Api.DTOs;

internal static class ApiDtoMapper
{
    public static UserResponse ToResponse(UserData user)
        => new(user.Id, user.Email, user.FullName, user.Role, user.Status);

    public static AuthenticationResponse ToResponse(AuthenticationData data)
        => new(
            "Bearer",
            data.SessionId,
            data.AccessToken,
            data.RefreshToken,
            data.AccessTokenExpiresAt,
            data.RefreshTokenExpiresAt,
            ToResponse(data.User));
}
