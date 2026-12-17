using MediatR;

namespace Egomet.Application.UseCases.Admin.ChangeUserStatusUseCase;

public sealed record ChangeUserStatusCommand(
    string UserId,
    string Status) : IRequest<UserData>;
