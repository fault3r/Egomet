
using System;
using Egomet.Core.Aggregates.UserAggregate;
using Egomet.Core.Repositories;
using Egomet.Core.ValueObjects;
using Egomet.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Egomet.Infrastructure.Repositories;

/// <summary>
/// Implements user repository operations using Entity Framework Core
/// to create, retrieve, update and delete user aggregates.
/// </summary>
public sealed class UserRepository(
    IDatabaseContext dbContext
) : IUserRepository
{
    private readonly IDatabaseContext _dbContext = dbContext;

    public async Task CreateAsync(
        UserAggregate user,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(user);

        await _dbContext.Users.AddAsync(
            user,
            cancellationToken
        );
    }

    public async Task<UserAggregate?> GetByIdAsync(
        IdentityValueObject identity,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(identity);

        return await _dbContext.Users.FirstOrDefaultAsync(
            x => x.Id == identity,
            cancellationToken
        );
    }

    public async Task<UserAggregate?> GetByEmailAsync(
        EmailValueObject email,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(email);

        return await _dbContext.Users.FirstOrDefaultAsync(
            x => x.Email == email,
            cancellationToken
        );
    }

    public async Task<IReadOnlyList<UserAggregate>> GetAllAsync(
        int skip,
        int take,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(skip);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(take);

        return await _dbContext.Users
            .AsNoTracking()
            .OrderBy(user => user.Id)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public Task UpdateAsync(
        UserAggregate user,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(user);

        _dbContext.Users.Update(user);

        return Task.CompletedTask;
    }

    public async Task DeleteAsync(
        IdentityValueObject identity,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(identity);

        var user = await GetByIdAsync(
            identity,
            cancellationToken
        );

        if (user is not null)
            _dbContext.Users.Remove(user);
    }
}
