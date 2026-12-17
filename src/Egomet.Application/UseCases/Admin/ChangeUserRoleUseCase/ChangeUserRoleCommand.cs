using MediatR;

namespace Egomet.Application.UseCases.Admin.ChangeUserRoleUseCase;

public sealed record ChangeUserRoleCommand(
    string UserId,
    string Role) : IRequest<UserData>;
