using Core.Domain.ValueObjects.Rating;
using FluentValidation;

namespace Core.Features.RatingUnit.Create;

public sealed class Validator : AbstractValidator<Command>
{
    public Validator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Invalid name").WithErrorCode(RatingCodes.InvalidUnit.Value);
    }
}