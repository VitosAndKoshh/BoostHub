using Core.Abstractions.Errors;

namespace Core.Domain.Errors.BoostSession;

public static class BoostSessionErrors
{
    public static Error InvalidOrderId =>
        new(BoostSessionCodes.InvalidOrderId, ErrorType.Validation, "Invalid order id");

    public static Error InvalidRatingRange =>
        new(BoostSessionCodes.InvalidRatingRange, ErrorType.Validation, "Invalid rating range");
}