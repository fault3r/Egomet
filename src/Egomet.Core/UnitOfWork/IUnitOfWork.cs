
using System;
using Egomet.Core.Messaging.Outbox;
using Egomet.Core.Repositories;

namespace Egomet.Core.UnitOfWork;

/// <summary>
/// Defines a unit of work for coordinating repository operations
/// and committing changes within a single transaction.
/// </summary>
public interface IUnitOfWork
{
    Task<int> CommitAsync(
        CancellationToken cancellationToken
    );

    IUserRepository UserRepository { get; }
    IEventOutbox EventOutbox { get; }
}