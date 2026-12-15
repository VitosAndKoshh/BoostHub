using Core.Abstractions.Errors;

namespace Core.Domain.ValueObjects.Rating;

public static class RatingErrors
{
    public static Error InvalidUnit =>
        new(RatingCodes.InvalidUnit, ErrorType.Validation, "The rating unit is invalid");
    
    public static Error InvalidValue =>
        new(RatingCodes.InvalidValue, ErrorType.Validation, "The rating value is invalid");
    
    public static Error InvalidRange =>
        new(RatingCodes.InvalidRange, ErrorType.Validation, "The rating range is invalid");
    
    public static Error MismatchedUnits =>
        new(RatingCodes.MismatchedUnits, ErrorType.Validation, "The rating units do not match");
}
