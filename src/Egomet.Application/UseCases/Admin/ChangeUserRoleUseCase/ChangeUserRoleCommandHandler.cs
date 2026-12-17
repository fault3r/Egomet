using Egomet.Application.Abstractions;
using Egomet.Application.Abstractions.Authentication;
using Egomet.Application.Exceptions;
using Egomet.Core.Repositories;
using Egomet.Core.ValueObjects;
using MediatR;

namespace Egomet.Application.UseCases.Admin.ChangeUserRoleUseCase;

public sealed class ChangeUserRoleCommandHandler(
    IUserRepository users,
    ISessionService sessions,
    IUnitOfWork unitOfWork,
    IEventOutbox eventOutbox,
    ICorrelationContext correlationContext)
    : IRequestHandler<ChangeUserRoleCommand, UserData>
{
    public async Task<UserData> Handle(
        ChangeUserRoleCommand request,
        CancellationToken cancellationToken)
    {
        var id = IdentityValueObject.Parse(request.UserId);
        var user = await users.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("User was not found.");

        var role = RoleValueObject.Parse(request.Role);
        if (role.IsAdmin)
            user.PromoteToAdmin();
        else
            user.DemoteToUser();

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
