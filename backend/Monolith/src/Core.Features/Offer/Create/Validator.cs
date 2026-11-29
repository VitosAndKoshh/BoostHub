using Core.Domain.Errors.Offer;
using FluentValidation;

namespace Core.Features.Offer.Create;

public sealed class Validator : AbstractValidator<Command>
{
    public Validator()
    {
        RuleFor(x => x.BoostRequestId)
            .NotEmpty().WithMessage(OfferErrors.InvalidBoostRequestId.Description)
            .WithErrorCode(OfferCodes.InvalidBoostRequestId.Value);
        
        RuleFor(x => x.Description)
            .NotEmpty().WithMessage(OfferErrors.InvalidDescription.Description)
            .WithErrorCode(OfferCodes.InvalidDescription.Value);
        
        RuleFor(x => x.PriceAmount)
            .GreaterThan(0)
            .WithMessage(OfferErrors.InvalidPrice.Description)
            .WithErrorCode(OfferCodes.InvalidPrice.Value);

        RuleFor(x => x.MaxCompletionDuration)
            .GreaterThan(0)
            .WithMessage(OfferErrors.InvalidMaxCompletionDuration.Description)
            .WithErrorCode(OfferCodes.InvalidMaxCompletionDuration.Value);
    }
}