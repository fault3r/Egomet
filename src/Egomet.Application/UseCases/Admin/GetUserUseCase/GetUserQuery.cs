using MediatR;

namespace Egomet.Application.UseCases.Admin.GetUserUseCase;

public sealed record GetUserQuery(string UserId) : IRequest<UserData>;
