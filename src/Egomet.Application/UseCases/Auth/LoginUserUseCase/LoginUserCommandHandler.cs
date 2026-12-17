using Egomet.Application.Abstractions;
using Egomet.Application.Abstractions.Authentication;
using Egomet.Application.Exceptions;
using Egomet.Core.Repositories;
using Egomet.Core.ValueObjects;
using MediatR;

namespace Egomet.Application.UseCases.Auth.LoginUserUseCase;

public sealed class LoginUserCommandHandler(
    IUserRepository users,
    IPasswordHasher passwordHasher,
    IAccessTokenService accessTokens,
    IRefreshTokenService refreshTokens,
    ISessionService sessions,
    IAuthTokenPolicy tokenPolicy,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider)
    : IRequestHandler<LoginUserCommand, AuthenticationData>
{
    public async Task<AuthenticationData> Handle(
        LoginUserCommand request,
        CancellationToken cancellationToken)
    {
        var email = EmailValueObject.Parse(request.Email);
        var user = await users.GetByEmailAsync(email, cancellationToken);

        if (user is null)
        {
            _ = passwordHasher.Verify(request.Password, passwordHasher.DummyHash);
            throw InvalidCredentials();
        }

        if (!passwordHasher.Verify(request.Password, user.PasswordHash.Value) ||
            !user.Status.IsActive)
            throw InvalidCredentials();

        var now = timeProvider.GetUtcNow();
        var sessionId = Guid.NewGuid().ToString("N");
        var refreshToken = refreshTokens.Generate();
        var refreshExpiresAt = now.Add(tokenPolicy.RefreshTokenLifetime);
        var session = new SessionData
        {
            RefreshTokenHash = refreshTokens.ComputeHash(refreshToken),
            RefreshTokenExpiresAt = refreshExpiresAt,
            SessionId = sessionId,
            Timestamp = now,
            LastAccessedAt = now,
            DeviceId = string.IsNullOrWhiteSpace(request.DeviceId)
                ? "unknown"
                : request.DeviceId.Trim(),
            IpAddress = request.IpAddress,
            UserId = user.Id.ToString(),
            Email = user.Email.Value,
            FullName = user.FullName.ToString(),
            Role = user.Role.ToString(),
            Status = user.Status.ToString()
        };

        await sessions.CreateAsync(session, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);

        return new AuthenticationData(
            sessionId,
            accessTokens.Generate(sessionId, user.Id.ToString(), user.Role.ToString()),
            refreshToken,
            now.Add(tokenPolicy.AccessTokenLifetime),
            refreshExpiresAt,
            UserDataMapper.From(user));
    }

    private static UnauthorizedException InvalidCredentials()
        => new("Invalid email or password.");
}
