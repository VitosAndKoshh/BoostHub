using Core.Abstractions.Errors;

namespace Core.Domain.BoostSession;

public static class BoostSessionErrors
{
    public static Error InvalidOrderId =>
        new(BoostSessionCodes.InvalidOrderId, ErrorType.Validation, "Invalid order id");

    public static Error InvalidRatingRange =>
        new(BoostSessionCodes.InvalidRatingRange, ErrorType.Validation, "Invalid rating range");
    
    public static Error InvalidRating =>
        new(BoostSessionCodes.InvalidRating, ErrorType.Validation, "Invalid rating");

    public static Error InvalidCreatedAt =>
        new(BoostSessionCodes.InvalidCreatedAt, ErrorType.Validation, "Invalid snapshot creation time");
}