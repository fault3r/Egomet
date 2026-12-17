using MediatR;

namespace Egomet.Application.UseCases.Admin.ListUsersUseCase;

public sealed record ListUsersQuery(int Skip, int Take)
    : IRequest<IReadOnlyList<UserData>>;
