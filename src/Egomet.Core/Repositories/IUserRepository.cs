
using System;
using Egomet.Core.Aggregates.UserAggregate;
using Egomet.Core.ValueObjects;

namespace Egomet.Core.Repositories;

/// <summary>
/// Defines persistence operations for managing user aggregates.
/// </summary>
public interface IUserRepository
{
    Task CreateAsync(
        UserAggregate user,
        CancellationToken cancellationToken
    );

    Task<UserAggregate?> GetByIdAsync(
        IdentityValueObject identity,
        CancellationToken cancellationToken
    );

    Task<UserAggregate?> GetByEmailAsync(
        EmailValueObject email,
        CancellationToken cancellationToken
    );

    Task<IReadOnlyList<UserAggregate>> GetAllAsync(
        int skip,
        int take,
        CancellationToken cancellationToken
    );

    Task UpdateAsync(
        UserAggregate user,
        CancellationToken cancellationToken
    );

    Task DeleteAsync(
        IdentityValueObject identity,
        CancellationToken cancellationToken
    );
}