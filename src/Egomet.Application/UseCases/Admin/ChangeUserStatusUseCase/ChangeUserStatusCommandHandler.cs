using Egomet.Application.Abstractions;
using Egomet.Application.Abstractions.Authentication;
using Egomet.Application.Exceptions;
using Egomet.Core.Repositories;
using Egomet.Core.ValueObjects;
using MediatR;

namespace Egomet.Application.UseCases.Admin.ChangeUserStatusUseCase;

public sealed class ChangeUserStatusCommandHandler(
    IUserRepository users,
    ISessionService sessions,
    IUnitOfWork unitOfWork,
    IEventOutbox eventOutbox,
    ICorrelationContext correlationContext)
    : IRequestHandler<ChangeUserStatusCommand, UserData>
{
    public async Task<UserData> Handle(
        ChangeUserStatusCommand request,
        CancellationToken cancellationToken)
    {
        var id = IdentityValueObject.Parse(request.UserId);
        var user = await users.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("User was not found.");

        var status = StatusValueObject.Parse(request.Status);
        if (status.IsActive)
            user.Activate();
        else if (status.IsLocked)
            user.Deactivate();
        else
            throw new ConflictException(
                "Pending is an initial registration status and cannot be assigned.");

        await sessions.InvalidateAllAsync(
            user.Id.ToString(),
            cancellationToken);
        await eventOutbox.EnqueueAsync(
            user.Events,
            correlationContext.CorrelationId
                ?? throw new InvalidOperationException(
                    "A correlation ID is required for domain events."),
            cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);

        return UserDataMapper.From(user);
    }
}
