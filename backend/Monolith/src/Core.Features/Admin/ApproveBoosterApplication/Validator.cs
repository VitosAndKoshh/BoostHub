using Core.Domain.Booster;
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
            ).WithErrorCode(BoosterCodes.InvalidId.Value);
    }
}
