
using System;
using Egomet.Core.ValueObjects;

namespace Egomet.Core.Interfaces;

/// <summary>
/// Defines the contract for a user aggregate
/// and its state-changing operations.
/// </summary>
public interface IUserAggregate
{
    IdentityValueObject Id { get; }
    EmailValueObject Email { get; }
    PasswordHashValueObject PasswordHash { get; }
    FullNameValueObject FullName { get; }
    RoleValueObject Role { get; }
    StatusValueObject Status { get; }

    void ChangePassword(PasswordHashValueObject newPasswordHash);
    void ChangeFullName(FullNameValueObject newFullName);
    void PromoteToAdmin();
    void DemoteToUser();
    void Activate();
    void Deactivate();
}
