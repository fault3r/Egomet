
using System;
using Egomet.Core.Messaging.Outbox;
using Egomet.Core.Repositories;
using Egomet.Core.UnitOfWork;
using Egomet.Infrastructure.Persistence.Contexts;

namespace Egomet.Infrastructure.UnitOfWork;

/// <summary>
/// Implements the unit of work pattern using Entity Framework Core
/// to coordinate repository operations and persist changes
/// within a single database context.
/// </summary>
public sealed class EfUnitOfWork(
    IDatabaseContext dbContext,
    IUserRepository userRepository,
    IEventOutbox eventOutbox)
    : IUnitOfWork
{
    private readonly IDatabaseContext _dbContext
        = dbContext;

    public IUserRepository UserRepository { get; }
        = userRepository;

    public IEventOutbox EventOutbox { get; }
        = eventOutbox;

    public async Task<int> CommitAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.SaveChangesAsync(
            cancellationToken);
    }
}
