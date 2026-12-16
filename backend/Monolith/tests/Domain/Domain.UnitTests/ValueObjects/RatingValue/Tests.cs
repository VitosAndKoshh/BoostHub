using Core.Domain.Abstractions;
using Core.Domain.ValueObjects.Rating;
using DomainRatingValue = Core.Domain.ValueObjects.Rating.RatingValue;

namespace Domain.UnitTests.ValueObjects.RatingValue;

public class Tests
{
    [Fact]
    public void Create_ShouldInitializeValueAndUnit()
    {
        var unitId = Guid.NewGuid();

        var rating = DomainRatingValue.Create(10, unitId);

        Assert.Equal(10, rating.Value);
        Assert.Equal(unitId, rating.UnitId);
    }

    [Fact]
    public void Create_WithEmptyUnitId_ShouldThrowExpectedError()
    {
        var exception = Assert.Throws<DomainException>(() => DomainRatingValue.Create(10, Guid.Empty));

        Assert.Equal(RatingErrors.InvalidUnit, exception.Error);
    }

    [Fact]
    public void EqualValuesAndUnits_ShouldBeEqual()
    {
        var unitId = Guid.NewGuid();
        var first = DomainRatingValue.Create(10, unitId);
        var second = DomainRatingValue.Create(10, unitId);

        Assert.Equal(first, second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
        Assert.NotEqual(first, DomainRatingValue.Create(11, unitId));
    }
}
