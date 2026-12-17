using MediatR;

namespace Egomet.Application.UseCases.Users.UserProfileUseCase;

public sealed record GetUserProfileQuery(string UserId) : IRequest<UserData>;
