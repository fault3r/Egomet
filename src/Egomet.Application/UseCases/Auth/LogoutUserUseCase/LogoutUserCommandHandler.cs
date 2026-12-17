using Egomet.Application.Abstractions.Authentication;
using Egomet.Application.Abstractions;
using MediatR;

namespace Egomet.Application.UseCases.Auth.LogoutUserUseCase;

public sealed class LogoutUserCommandHandler(
    ISessionService sessions,
    IUnitOfWork unitOfWork)
    : IRequestHandler<LogoutUserCommand>
{
    public async Task Handle(
        LogoutUserCommand request,
        CancellationToken cancellationToken)
    {
        await sessions.InvalidateAsync(request.SessionId, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);
    }
}
