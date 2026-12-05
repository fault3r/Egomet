
using System;
using Egomet.Core.Aggregates.UserAggregate;
using Egomet.Core.Repositories;
using Egomet.Core.ValueObjects;
using Egomet.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Egomet.Infrastructure.Repositories;

public sealed class UserRepository(
    IDatabaseContext context
) : IUserRepository
{
    private readonly IDatabaseContext _context = context
        ?? throw new ArgumentNullException(nameof(context));

    public async Task CreateAsync(
        UserAggregate user,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(user);

        await _context.Users
            .AddAsync(user, cancellationToken);
    }

    public async Task<UserAggregate?> GetByIdAsync(
        IdentityValueObject identity,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(identity);

        return await _context.Users
            .FirstOrDefaultAsync(
                predicate: x => x.Id == identity,
                cancellationToken
            );
    }

    public async Task<UserAggregate?> GetByEmailAsync(
        EmailValueObject email,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(email);

        return await _context.Users
            .FirstOrDefaultAsync(
                predicate: x => x.Email == email,
                cancellationToken
            );
    }

    public Task UpdateAsync(
        UserAggregate user,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(user);

        _context.Users.Update(user);

        return Task.CompletedTask;
    }

    public async Task DeleteAsync(
        IdentityValueObject identity,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(identity);

        var user = await GetByIdAsync(identity, cancellationToken);

        if (user is not null)
            _context.Users.Remove(user);
    }
}
