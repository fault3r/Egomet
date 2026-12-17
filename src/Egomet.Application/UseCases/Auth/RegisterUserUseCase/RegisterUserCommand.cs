using MediatR;

namespace Egomet.Application.UseCases.Auth.RegisterUserUseCase;

public sealed record RegisterUserCommand(
    string Email,
    string Password,
    string FullName) : IRequest<UserData>;
