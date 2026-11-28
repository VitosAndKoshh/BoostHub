using Core.Domain.Errors.Rating;
using Core.Domain.Exceptions;

namespace Core.Domain.ValueObjects;

public sealed class RatingRange : ValueObjectBase
{
    // For EF Core
    private RatingRange()
    {
        Start = null!;
        End = null!;
    }

    private RatingRange(RatingValue start, RatingValue end)
    {
        Start = start;
        End = end;
    }

    public RatingValue Start { get; private set; }
    public RatingValue End { get; private set; }

    public static RatingRange Create(RatingValue start, RatingValue end)
    {
        if (start is null || end is null)
            throw new DomainException(RatingErrors.InvalidRange);

        if (start.UnitId != end.UnitId)
            throw new DomainException(RatingErrors.MismatchedUnits);

        if (end.Value <= start.Value)
            throw new DomainException(RatingErrors.InvalidRange);

        return new RatingRange(start, end);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Start;
        yield return End;
    }
}