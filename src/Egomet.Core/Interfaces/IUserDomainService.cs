
using System;
using Egomet.Core.Aggregates.UserAggregate;
using Egomet.Core.Common;
using Egomet.Core.ValueObjects;

namespace Egomet.Core.Interfaces;

/// <summary>
/// Defines domain-level services for user availability verification
/// and credential validation.
/// </summary>
public interface IUserDomainService
{
    Task<Result> VerifyAvailabilityAsync(
        EmailValueObject email,
        CancellationToken cancellationToken
    );

    Task<Result<UserAggregate>> VerifyCredentialsAsync(
        EmailValueObject email,
        string password,
        CancellationToken cancellationToken
    );
}
