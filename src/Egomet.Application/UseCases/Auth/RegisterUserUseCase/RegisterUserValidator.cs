using Egomet.Core.ValueObjects;
using FluentValidation;

namespace Egomet.Application.UseCases.Auth.RegisterUserUseCase;

public sealed class RegisterUserValidator
    : AbstractValidator<RegisterUserCommand>
{
    public RegisterUserValidator()
    {
        RuleFor(command => command.Email)
            .NotEmpty()
            .Must(value => EmailValueObject.TryParse(value, out _))
            .WithMessage("A valid email address is required.");

        RuleFor(command => command.Password)
            .NotEmpty()
            .MinimumLength(8)
            .MaximumLength(128);

        RuleFor(command => command.FullName)
            .NotEmpty()
            .Must(value => FullNameValueObject.TryParse(value, out _))
            .WithMessage("A valid full name is required.");
    }
}
