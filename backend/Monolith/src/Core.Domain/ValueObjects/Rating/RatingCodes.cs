using Core.Abstractions.Primitives;

namespace Core.Domain.ValueObjects.Rating;

public sealed class RatingCodes
{
    public static readonly ErrorCode InvalidUnit = new("rating.invalid-unit");
    public static readonly ErrorCode InvalidValue = new("rating.invalid-value");
    public static readonly ErrorCode InvalidRange = new("rating.invalid-range");
    public static readonly ErrorCode MismatchedUnits = new("rating.units.mismatch");
}
