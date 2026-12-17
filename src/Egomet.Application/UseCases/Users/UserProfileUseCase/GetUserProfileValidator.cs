using Egomet.Core.ValueObjects;
using FluentValidation;

namespace Egomet.Application.UseCases.Users.UserProfileUseCase;

public sealed class GetUserProfileValidator
    : AbstractValidator<GetUserProfileQuery>
{
    public GetUserProfileValidator()
    {
        RuleFor(query => query.UserId)
            .NotEmpty()
            .Must(value => IdentityValueObject.TryParse(value, out _))
            .WithMessage("A valid user ID is required.");
    }
}
