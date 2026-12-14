using Core.Abstractions.Errors;

namespace Core.Domain.ValueObjects.Rating;

public static class RatingErrors
{
    public static Error InvalidUnit =>
        new(RatingCodes.InvalidUnit, ErrorType.Validation, "Invalid rating unit");
    
    public static Error InvalidValue =>
        new(RatingCodes.InvalidValue, ErrorType.Validation, "Invalid rating value");
    
    public static Error InvalidRange =>
        new(RatingCodes.InvalidRange, ErrorType.Validation, "Invalid rating range");
    
    public static Error MismatchedUnits =>
        new(RatingCodes.MismatchedUnits, ErrorType.Validation, "Mismatched rating units");
}
