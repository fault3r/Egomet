using FluentValidation;

namespace Egomet.Application.UseCases.Auth.LogoutUserUseCase;

public sealed class LogoutUserValidator
    : AbstractValidator<LogoutUserCommand>
{
    public LogoutUserValidator()
    {
        RuleFor(command => command.SessionId)
            .NotEmpty()
            .MaximumLength(64);
    }
}
