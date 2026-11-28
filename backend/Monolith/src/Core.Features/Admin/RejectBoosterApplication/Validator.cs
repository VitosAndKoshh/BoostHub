using Core.Domain.Errors.BoosterApplication;
using FluentValidation;

namespace Core.Features.Admin.RejectBoosterApplication;

public sealed class Validator : AbstractValidator<Command>
{
    public Validator()
    {
        RuleFor(x => x.BoosterApplicationId)
            .NotEmpty()
            .WithMessage("Invalid application id").WithErrorCode(BoosterApplicationCodes.InvalidId.Value);
        
        RuleFor(x => x.RejectionReason)
            .NotEmpty()
            .WithMessage("Invalid rejection reason").WithErrorCode(BoosterApplicationCodes.InvalidRejectionReason.Value);
    }
}
