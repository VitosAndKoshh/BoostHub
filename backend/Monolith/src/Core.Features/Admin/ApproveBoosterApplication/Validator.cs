using Core.Domain.Errors.BoosterApplication;
using FluentValidation;

namespace Core.Features.Admin.ApproveBoosterApplication;

public sealed class Validator : AbstractValidator<Command>
{
    public Validator()
    {
        RuleFor(x => x.BoosterApplicationId)
            .NotEmpty()
            .WithMessage(
                "Invalid booster application id"
            ).WithErrorCode(BoosterApplicationCodes.InvalidId.Value);
    }
}
