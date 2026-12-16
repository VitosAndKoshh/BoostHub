using Core.Abstractions.Errors;

namespace Core.Domain.Offer;

public static class OfferErrors
{
    public static Error InvalidBoostRequestId =>
        new(OfferCodes.InvalidBoostRequestId, ErrorType.Validation, "The boost request ID is invalid");

    public static Error InvalidBoosterId =>
        new(OfferCodes.InvalidBoosterId, ErrorType.Validation, "The booster ID is invalid");

    public static Error InvalidPrice =>
        new(OfferCodes.InvalidPrice, ErrorType.Validation, "The price is invalid");

    public static Error InvalidDescription =>
        new(OfferCodes.InvalidDescription, ErrorType.Validation, "The description is invalid");

    public static Error InvalidMaxCompletionDuration =>
        new(
            OfferCodes.InvalidMaxCompletionDuration,
            ErrorType.Validation,
            "The maximum completion duration is invalid");
    
    public static Error NotAvailableForCustomer =>
        new(OfferCodes.NotAvailableForCustomer, ErrorType.Forbidden, "The offer is not available for the current customer");

    public static Error NotAvailableForBooster =>
        new(OfferCodes.NotAvailableForBooster, ErrorType.Forbidden, "The offer is not available for the current booster");
    
    public static Error OfferAlreadyAccepted =>
        new(OfferCodes.OfferAlreadyAccepted, ErrorType.Conflict, "The offer is already accepted");

    public static Error OfferAlreadyRejected =>
        new(OfferCodes.OfferAlreadyRejected, ErrorType.Conflict, "The offer is already rejected");

    public static Error OfferAlreadyWithdrawn =>
        new(OfferCodes.OfferAlreadyWithdrawn, ErrorType.Conflict, "The offer is already withdrawn");
    
    public static Error OfferAlreadyExpired =>
        new(OfferCodes.OfferAlreadyExpired, ErrorType.Conflict, "The offer is already expired");
    
    public static Error NotFound =>
        new(OfferCodes.NotFound, ErrorType.NotFound, "The offer was not found");
}
