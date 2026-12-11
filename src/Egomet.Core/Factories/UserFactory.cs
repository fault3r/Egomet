
using System;
using Egomet.Core.Aggregates.UserAggregate;
using Egomet.Core.ValueObjects;

namespace Egomet.Core.Factories;

/// <summary>
/// Provides factory methods for creating user aggregates
/// with default or specified values.
/// </summary>
public sealed class UserFactory
{
    public static UserAggregate Create(
        EmailValueObject email,
        PasswordHashValueObject passwordHash,
        FullNameValueObject fullname)
    {
        var defaultId = IdentityValueObject.From(Guid.NewGuid());
        var defaultRole = RoleValueObject.User;
        var defaultStatus = StatusValueObject.Pending;

        return UserAggregate.Create(
            defaultId,
            email,
            passwordHash,
            fullname,
            defaultRole,
            defaultStatus
        );
    }

    public static UserAggregate From(
        IdentityValueObject id,
        EmailValueObject email,
        PasswordHashValueObject passwordHash,
        FullNameValueObject fullName,
        RoleValueObject role,
        StatusValueObject status)
    {
        return UserAggregate.Create(
            id,
            email,
            passwordHash,
            fullName,
            role,
            status
        );
    }
}
