
using System;
using Egomet.Core.Aggregates.UserAggregate;
using Egomet.Core.Common;
using Egomet.Core.Exceptions;
using Egomet.Core.Factories;
using Egomet.Core.Interfaces;
using Egomet.Core.Repositories;
using Egomet.Core.Security;
using Egomet.Core.ValueObjects;

namespace Egomet.Core.DomainServices;

/// <summary>
/// Provides domain-level services for user creation,
/// availability verification, and credential validation.
/// </summary>
public sealed class UserDomainService(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher)
    : IUserDomainService
{
    private readonly IUserRepository _userRepository
         = userRepository;

    private readonly IPasswordHasher _passwordHasher
        = passwordHasher;

    public Result<UserAggregate> CreateUser(
    string email,
    string password,
    string fullName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        ArgumentException.ThrowIfNullOrWhiteSpace(password);
        ArgumentException.ThrowIfNullOrWhiteSpace(fullName);

        try
        {
            var emailValue = EmailValueObject.Parse(email);

            var hash = _passwordHasher.Compute(password);
            var passwordHashValue = PasswordHashValueObject.Parse(hash);

            var fullNameValue = FullNameValueObject.Parse(fullName);

            var user = UserFactory.Create(
                emailValue,
                passwordHashValue,
                fullNameValue
            );

            return Result<UserAggregate>.Success(user);
        }
        catch (DomainException ex)
        {
            return Result<UserAggregate>.Failure(ex.Message);
        }
    }

    public async Task<Result> VerifyAvailabilityAsync(
        EmailValueObject email,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(email);

        var user = await _userRepository.GetByEmailAsync(
            email, cancellationToken);

        return user is null
            ? Result.Success()
            : Result.Failure("Email address is already registered.");
    }

    public async Task<Result<UserAggregate>> VerifyCredentialsAsync(
        EmailValueObject email,
        string password,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(email);
        ArgumentException.ThrowIfNullOrWhiteSpace(password);

        var user = await _userRepository.GetByEmailAsync(
            email, cancellationToken);

        if (user is null)
        {
            _ = _passwordHasher.Verify(
                raw: password,
                hash: _passwordHasher.DummyHash
            );

            return Result<UserAggregate>.Failure(
                "Invalid email or password.");
        }

        var isPasswordValid = _passwordHasher.Verify(
            raw: password,
            hash: user.PasswordHash
        );

        if (!isPasswordValid)
            return Result<UserAggregate>.Failure(
                "Invalid email or password.");

        return Result<UserAggregate>.Success(user);
    }
}