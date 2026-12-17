using Egomet.Application.Abstractions;
using Egomet.Application.Abstractions.Authentication;
using Egomet.Application.Exceptions;
using Egomet.Core.Aggregates.UserAggregate;
using Egomet.Core.Factories;
using Egomet.Core.Repositories;
using Egomet.Core.ValueObjects;
using MediatR;

namespace Egomet.Application.UseCases.Auth.RegisterUserUseCase;

public sealed class RegisterUserCommandHandler(
    IUserRepository users,
    IPasswordHasher passwordHasher,
    IUnitOfWork unitOfWork,
    IEventOutbox eventOutbox,
    ICorrelationContext correlationContext)
    : IRequestHandler<RegisterUserCommand, UserData>
{
    public async Task<UserData> Handle(
        RegisterUserCommand request,
        CancellationToken cancellationToken)
    {
        var email = EmailValueObject.Parse(request.Email);
        if (await users.GetByEmailAsync(email, cancellationToken) is not null)
            throw new ConflictException(
                "An account with this email address already exists.");

        var user = UserFactory.Create(
            email,
            PasswordHashValueObject.Parse(
                passwordHasher.Compute(request.Password)),
            FullNameValueObject.Parse(request.FullName));

        await users.CreateAsync(user, cancellationToken);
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
