
using System;
using Egomet.Core.Aggregates.UserAggregate;
using Egomet.Core.Common;
using Egomet.Core.ValueObjects;
using Egomet.Infrastructure.Messaging.Outbox;
using Egomet.Infrastructure.Security;

namespace JIT;

public class JITTest
{
    [Fact]
    public void MainTest()
    {
        var user = new UserAggregate(IdentityValueObject.From(Guid.NewGuid()));
        user.DemoteToUser();
        Console.WriteLine();

        Assert.True(true);
    }
}
