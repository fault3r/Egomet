using Egomet.Core.ValueObjects;
using FluentValidation;

namespace Egomet.Application.UseCases.Admin.ChangeUserRoleUseCase;

public sealed class ChangeUserRoleValidator
    : AbstractValidator<ChangeUserRoleCommand>
{
    public ChangeUserRoleValidator()
    {
        RuleFor(command => command.UserId)
            .NotEmpty()
            .Must(value => IdentityValueObject.TryParse(value, out _))
            .WithMessage("A valid user ID is required.");

        RuleFor(command => command.Role)
            .NotEmpty()
            .Must(value => RoleValueObject.TryParse(value, out _))
            .WithMessage("Role must be 'user' or 'admin'.");
    }
}
