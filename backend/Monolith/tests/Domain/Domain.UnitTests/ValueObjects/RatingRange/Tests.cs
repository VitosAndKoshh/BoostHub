using Core.Domain.Abstractions;
using Core.Domain.ValueObjects.Rating;
using DomainRatingRange = Core.Domain.ValueObjects.Rating.RatingRange;
using DomainRatingValue = Core.Domain.ValueObjects.Rating.RatingValue;

namespace Domain.UnitTests.ValueObjects.RatingRange;

public class Tests
{
    [Fact]
    public void Create_ShouldInitializeStartAndEnd()
    {
        var unitId = Guid.NewGuid();
        var start = DomainRatingValue.Create(1, unitId);
        var end = DomainRatingValue.Create(5, unitId);

        var range = DomainRatingRange.Create(start, end);

        Assert.Same(start, range.Start);
        Assert.Same(end, range.End);
    }

    [Fact]
    public void Create_WithNullValue_ShouldThrowExpectedError()
    {
        var exception = Assert.Throws<DomainException>(() =>
            DomainRatingRange.Create(null!, DomainRatingValue.Create(5, Guid.NewGuid())));

        Assert.Equal(RatingErrors.InvalidRange, exception.Error);
    }

    [Fact]
    public void Create_WithDifferentUnits_ShouldThrowExpectedError()
    {
        var exception = Assert.Throws<DomainException>(() =>
            DomainRatingRange.Create(
                DomainRatingValue.Create(1, Guid.NewGuid()),
                DomainRatingValue.Create(5, Guid.NewGuid())));

        Assert.Equal(RatingErrors.MismatchedUnits, exception.Error);
    }

    [Fact]
    public void Create_WhenEndIsNotGreaterThanStart_ShouldThrowExpectedError()
    {
        var unitId = Guid.NewGuid();

        var exception = Assert.Throws<DomainException>(() =>
            DomainRatingRange.Create(DomainRatingValue.Create(5, unitId), DomainRatingValue.Create(5, unitId)));

        Assert.Equal(RatingErrors.InvalidRange, exception.Error);
    }

    [Fact]
    public void EqualRanges_ShouldBeEqual()
    {
        var unitId = Guid.NewGuid();
        var first = DomainRatingRange.Create(DomainRatingValue.Create(1, unitId), DomainRatingValue.Create(5, unitId));
        var second = DomainRatingRange.Create(DomainRatingValue.Create(1, unitId), DomainRatingValue.Create(5, unitId));

        Assert.Equal(first, second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }
}
