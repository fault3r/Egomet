using Egomet.Core.Aggregates.UserAggregate;

namespace Egomet.Application.UseCases;

internal static class UserDataMapper
{
    public static UserData From(UserAggregate user)
        => new(
            user.Id.ToString(),
            user.Email.Value,
            user.FullName.ToString(),
            user.Role.ToString(),
            user.Status.ToString());
}
