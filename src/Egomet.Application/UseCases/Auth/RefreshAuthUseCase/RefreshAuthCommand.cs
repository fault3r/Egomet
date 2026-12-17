using MediatR;

namespace Egomet.Application.UseCases.Auth.RefreshAuthUseCase;

public sealed record RefreshAuthCommand(
    string SessionId,
    string RefreshToken) : IRequest<AuthenticationData>;
