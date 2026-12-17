using Egomet.Core.Aggregates.UserAggregate;
using Egomet.Core.Aggregates.UserAggregate.Events;
using Egomet.Core.ValueObjects;

namespace Egomet.Tests.Egomet.Core.Tests.Aggregates;

public sealed class UserAggregateTests
{
    [Fact]
    public void Activate_PendingUser_MakesUserActiveAndRaisesEvent()
    {
        var user = UserAggregate.Create(
            IdentityValueObject.New(),
            EmailValueObject.Parse("pending@example.com"),
            PasswordHashValueObject.Parse("hash"),
            FullNameValueObject.Parse("Pending User"),
            RoleValueObject.User,
            StatusValueObject.Pending);

        user.ClearEvents();
        user.Activate();

        Assert.True(user.Status.IsActive);
        Assert.Single(user.Events);
        Assert.IsType<UserStatusChangedEvent>(user.Events.Single());
    }
}
