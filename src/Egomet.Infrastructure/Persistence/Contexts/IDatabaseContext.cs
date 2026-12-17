
using System;
using Egomet.Core.Aggregates.UserAggregate;
using Egomet.Application.Abstractions.Authentication;
using Egomet.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Egomet.Infrastructure.Persistence.Contexts;

/// <summary>
/// Defines the database context contract for accessing
/// application entities and coordinating persistence operations
/// through Entity Framework Core.
/// </summary>
public interface IDatabaseContext
{
     DbSet<UserAggregate> Users { get; }
     DbSet<EventMessage> Events { get; }
     DbSet<SessionData> Sessions { get; }

     ChangeTracker ChangeTracker { get; }
     DatabaseFacade Database { get; }

     Task<int> SaveChangesAsync(
          CancellationToken cancellationToken
     );
}
