using Egomet.Application.Exceptions;
using Egomet.Core.Repositories;
using Egomet.Core.ValueObjects;
using MediatR;

namespace Egomet.Application.UseCases.Users.UserProfileUseCase;

public sealed class GetUserProfileQueryHandler(IUserRepository users)
    : IRequestHandler<GetUserProfileQuery, UserData>
{
    public async Task<UserData> Handle(
        GetUserProfileQuery request,
        CancellationToken cancellationToken)
    {
        var id = IdentityValueObject.Parse(request.UserId);
        var user = await users.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("User was not found.");

        return UserDataMapper.From(user);
    }
}
