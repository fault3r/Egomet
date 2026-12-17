using Egomet.Core.ValueObjects;
using FluentValidation;

namespace Egomet.Application.UseCases.Admin.ChangeUserStatusUseCase;

public sealed class ChangeUserStatusValidator
    : AbstractValidator<ChangeUserStatusCommand>
{
    public ChangeUserStatusValidator()
    {
        RuleFor(command => command.UserId)
            .NotEmpty()
            .Must(value => IdentityValueObject.TryParse(value, out _))
            .WithMessage("A valid user ID is required.");

        RuleFor(command => command.Status)
            .NotEmpty()
            .Must(value => StatusValueObject.TryParse(value, out var status) &&
                (status!.IsActive || status.IsLocked))
            .WithMessage("Status must be 'active' or 'locked'.");
    }
}
