using MediatR;

namespace Egomet.Application.UseCases.Auth.LogoutUserUseCase;

public sealed record LogoutUserCommand(string SessionId) : IRequest;
