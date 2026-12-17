using Egomet.Core.Repositories;
using MediatR;

namespace Egomet.Application.UseCases.Admin.ListUsersUseCase;

public sealed class ListUsersQueryHandler(IUserRepository users)
    : IRequestHandler<ListUsersQuery, IReadOnlyList<UserData>>
{
    public async Task<IReadOnlyList<UserData>> Handle(
        ListUsersQuery request,
        CancellationToken cancellationToken)
    {
        var usersPage = await users.GetAllAsync(
            request.Skip,
            request.Take,
            cancellationToken);

        return usersPage.Select(UserDataMapper.From).ToArray();
    }
}
