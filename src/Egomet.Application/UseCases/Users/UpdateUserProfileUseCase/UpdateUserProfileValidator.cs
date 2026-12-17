using Egomet.Core.ValueObjects;
using FluentValidation;

namespace Egomet.Application.UseCases.Users.UpdateUserProfileUseCase;

public sealed class UpdateUserProfileValidator
    : AbstractValidator<UpdateUserProfileCommand>
{
    public UpdateUserProfileValidator()
    {
        RuleFor(command => command.UserId)
            .NotEmpty()
            .Must(value => IdentityValueObject.TryParse(value, out _))
            .WithMessage("A valid user ID is required.");

        RuleFor(command => command.FullName)
            .NotEmpty()
            .Must(value => FullNameValueObject.TryParse(value, out _))
            .WithMessage("A valid full name is required.");
    }
}
