using Egomet.Application.Abstractions;
using Egomet.Application.Exceptions;
using Egomet.Core.Repositories;
using Egomet.Core.ValueObjects;
using MediatR;

namespace Egomet.Application.UseCases.Users.UpdateUserProfileUseCase;

public sealed class UpdateUserProfileCommandHandler(
    IUserRepository users,
    IUnitOfWork unitOfWork,
    IEventOutbox eventOutbox,
    ICorrelationContext correlationContext)
    : IRequestHandler<UpdateUserProfileCommand, UserData>
{
    public async Task<UserData> Handle(
        UpdateUserProfileCommand request,
        CancellationToken cancellationToken)
    {
        var id = IdentityValueObject.Parse(request.UserId);
        var user = await users.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("User was not found.");

        user.ChangeFullName(FullNameValueObject.Parse(request.FullName));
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
