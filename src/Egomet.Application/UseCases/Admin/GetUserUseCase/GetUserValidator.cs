using Egomet.Core.ValueObjects;
using FluentValidation;

namespace Egomet.Application.UseCases.Admin.GetUserUseCase;

public sealed class GetUserValidator : AbstractValidator<GetUserQuery>
{
    public GetUserValidator()
    {
        RuleFor(query => query.UserId)
            .NotEmpty()
            .Must(value => IdentityValueObject.TryParse(value, out _))
            .WithMessage("A valid user ID is required.");
    }
}
