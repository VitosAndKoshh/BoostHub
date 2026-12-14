using Core.Domain.Booster;
using FluentValidation;

namespace Core.Features.Admin.RejectBoosterApplication;

public sealed class Validator : AbstractValidator<Command>
{
    public Validator()
    {
        RuleFor(x => x.BoosterApplicationId)
            .NotEmpty()
            .WithMessage("Invalid application id").WithErrorCode(BoosterCodes.InvalidId.Value);
        
        RuleFor(x => x.RejectionReason)
            .NotEmpty()
            .WithMessage("Invalid rejection reason").WithErrorCode(BoosterCodes.InvalidRejectionReason.Value);
    }
}
