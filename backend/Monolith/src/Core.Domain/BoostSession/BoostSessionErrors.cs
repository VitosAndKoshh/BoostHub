using Core.Abstractions.Errors;

namespace Core.Domain.BoostSession;

public static class BoostSessionErrors
{
    public static Error InvalidOrderId =>
        new(BoostSessionCodes.InvalidOrderId, ErrorType.Validation, "The order ID is invalid");

    public static Error InvalidRatingRange =>
        new(BoostSessionCodes.InvalidRatingRange, ErrorType.Validation, "The rating range is invalid");
    
    public static Error InvalidRating =>
        new(BoostSessionCodes.InvalidRating, ErrorType.Validation, "The rating is invalid");

    public static Error InvalidCreatedAt =>
        new(BoostSessionCodes.InvalidCreatedAt, ErrorType.Validation, "The snapshot creation time is invalid");
}
