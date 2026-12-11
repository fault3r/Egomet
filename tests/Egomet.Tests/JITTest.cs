
using System;
using Egomet.Core.Abstraction;
using Egomet.Core.Aggregates.UserAggregate;
using Egomet.Core.Aggregates.UserAggregate.Events;
using Egomet.Core.Factories;
using Egomet.Core.ValueObjects;
using Microsoft.VisualBasic;
using Xunit;
using static Egomet.Core.ValueObjects.RoleValueObject;

namespace Egomet.Tests;

public class JITTest
{
    [Fact]
    public void JustInTimeTest()
    {
        Console.WriteLine("test started..");
        var x = UserFactory.Create(
            EmailValueObject.Parse("hamed@e.com"),
            PasswordHashValueObject.Parse("adsajda87d98a7d987ad9a9"),
            FullNameValueObject.Parse("hamed damavansi")
        );

        Console.WriteLine(x.ToString());
        foreach (var item in x.Events)
            Console.WriteLine(item.ToString());
    }
}