
using System;
using Egomet.Application.Abstractions;
using Egomet.Application.Exceptions;
using Egomet.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Egomet.Infrastructure.UnitOfWork;

/// <summary>
/// Implements the unit of work pattern using Entity Framework Core
/// to coordinate repository operations and persist changes
/// within a single database context.
/// </summary>
public sealed class EfUnitOfWork(
    IDatabaseContext dbContext)
    : IUnitOfWork
{
    private readonly IDatabaseContext _dbContext
        = dbContext;

    public async Task<int> CommitAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            throw new ConflictException(
                "The resource was changed by another request. Retry the operation.",
                exception);
        }
        catch (DbUpdateException exception) when (
            exception.GetBaseException() is PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation
            })
        {
            throw new ConflictException(
                "A resource with the same unique value already exists.",
                exception);
        }
    }
}
