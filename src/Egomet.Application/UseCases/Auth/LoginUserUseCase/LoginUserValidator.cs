using Egomet.Core.ValueObjects;
using FluentValidation;

namespace Egomet.Application.UseCases.Auth.LoginUserUseCase;

public sealed class LoginUserValidator : AbstractValidator<LoginUserCommand>
{
    public LoginUserValidator()
    {
        RuleFor(command => command.Email)
            .NotEmpty()
            .Must(value => EmailValueObject.TryParse(value, out _))
            .WithMessage("A valid email address is required.");

        RuleFor(command => command.Password)
            .NotEmpty()
            .MaximumLength(128);

        RuleFor(command => command.IpAddress)
            .NotEmpty()
            .MaximumLength(64);

        RuleFor(command => command.DeviceId)
            .MaximumLength(200);
    }
}
