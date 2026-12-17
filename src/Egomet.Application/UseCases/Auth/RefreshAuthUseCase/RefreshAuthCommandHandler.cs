using Egomet.Application.Abstractions;
using Egomet.Application.Abstractions.Authentication;
using Egomet.Application.Exceptions;
using Egomet.Core.Repositories;
using Egomet.Core.ValueObjects;
using MediatR;

namespace Egomet.Application.UseCases.Auth.RefreshAuthUseCase;

public sealed class RefreshAuthCommandHandler(
    IUserRepository users,
    ISessionService sessions,
    IRefreshTokenService refreshTokens,
    IAccessTokenService accessTokens,
    IAuthTokenPolicy tokenPolicy,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider)
    : IRequestHandler<RefreshAuthCommand, AuthenticationData>
{
    public async Task<AuthenticationData> Handle(
        RefreshAuthCommand request,
        CancellationToken cancellationToken)
    {
        var session = await sessions.GetAsync(
            request.SessionId,
            cancellationToken);

        if (session is null ||
            !refreshTokens.Verify(request.RefreshToken, session.RefreshTokenHash))
            throw InvalidRefreshToken();

        var userId = IdentityValueObject.Parse(session.UserId);
        var user = await users.GetByIdAsync(userId, cancellationToken);
        if (user is null || !user.Status.IsActive)
            throw InvalidRefreshToken();

        var now = timeProvider.GetUtcNow();
        var refreshToken = refreshTokens.Generate();
        var refreshExpiresAt = now.Add(tokenPolicy.RefreshTokenLifetime);

        session.RefreshTokenHash = refreshTokens.ComputeHash(refreshToken);
        session.RefreshTokenExpiresAt = refreshExpiresAt;
        session.LastAccessedAt = now;
        session.Email = user.Email.Value;
        session.FullName = user.FullName.ToString();
        session.Role = user.Role.ToString();
        session.Status = user.Status.ToString();

        await unitOfWork.CommitAsync(cancellationToken);

        return new AuthenticationData(
            session.SessionId,
            accessTokens.Generate(
                session.SessionId,
                user.Id.ToString(),
                user.Role.ToString()),
            refreshToken,
            now.Add(tokenPolicy.AccessTokenLifetime),
            refreshExpiresAt,
            UserDataMapper.From(user));
    }

    private static UnauthorizedException InvalidRefreshToken()
        => new("The refresh token is invalid or expired.");
}
