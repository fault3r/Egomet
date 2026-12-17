using FluentValidation;

namespace Egomet.Application.UseCases.Auth.RefreshAuthUseCase;

public sealed class RefreshAuthValidator
    : AbstractValidator<RefreshAuthCommand>
{
    public RefreshAuthValidator()
    {
        RuleFor(command => command.SessionId)
            .NotEmpty()
            .MaximumLength(64);

        RuleFor(command => command.RefreshToken)
            .NotEmpty()
            .MaximumLength(256);
    }
}
