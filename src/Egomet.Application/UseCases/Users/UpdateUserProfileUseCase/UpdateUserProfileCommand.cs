using MediatR;

namespace Egomet.Application.UseCases.Users.UpdateUserProfileUseCase;

public sealed record UpdateUserProfileCommand(
    string UserId,
    string FullName) : IRequest<UserData>;
