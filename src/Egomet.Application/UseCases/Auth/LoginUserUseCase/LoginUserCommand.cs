using MediatR;

namespace Egomet.Application.UseCases.Auth.LoginUserUseCase;

public sealed record LoginUserCommand(
    string Email,
    string Password,
    string? DeviceId,
    string IpAddress) : IRequest<AuthenticationData>;
