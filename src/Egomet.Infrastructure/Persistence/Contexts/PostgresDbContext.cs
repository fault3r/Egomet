
using System;
using Egomet.Core.Aggregates.UserAggregate;
using Egomet.Application.Abstractions.Authentication;
using Egomet.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace Egomet.Infrastructure.Persistence.Contexts;

/// <summary>
/// Provides the PostgreSQL Entity Framework Core database context
/// for managing users, authentication sessions and outbox events.
/// </summary>
public sealed class PostgresDbContext(
    DbContextOptions<PostgresDbContext> options
) : DbContext(options), IDatabaseContext
{
    public DbSet<UserAggregate> Users
        => Set<UserAggregate>();

    public DbSet<EventMessage> Events
        => Set<EventMessage>();

    public DbSet<SessionData> Sessions
        => Set<SessionData>();

    protected override void OnModelCreating(
        ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.HasPostgresExtension("citext");
        builder.ApplyConfigurationsFromAssembly(
            typeof(PostgresDbContext).Assembly);
    }
}