using Core.Domain.Errors.Rating;
using Core.Domain.Exceptions;

namespace Core.Domain.ValueObjects;

public sealed class RatingValue : ValueObjectBase
{
    // For EF Core
    private RatingValue() { }

    private RatingValue(int value, Guid unitId)
    {
        Value = value;
        UnitId = unitId;
    }

    public int Value { get; private set; }
    public Guid UnitId { get; private set; }

    public static RatingValue Create(int value, Guid unitId)
    {
        if (unitId == Guid.Empty)
            throw new DomainException(RatingErrors.InvalidUnit);

        return new RatingValue(value, unitId);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
        yield return UnitId;
    }
}
