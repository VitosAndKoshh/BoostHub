using Core.Domain.Abstractions;
using Core.Domain.BoostSession;
using Core.Domain.ValueObjects.Rating;

namespace Domain.UnitTests.Entities.BoostSession;

public class Tests
{
    private static readonly Guid UnitId = Guid.NewGuid();

    [Fact]
    public void Create_ShouldInitializeSession()
    {
        var orderId = Guid.NewGuid();
        var range = ValidRange();
        var start = DateTimeOffset.UtcNow;

        var session = BoostSessionEntity.Create(orderId, range);

        Assert.NotEqual(Guid.Empty, session.Id);
        Assert.Equal(orderId, session.OrderId);
        Assert.Same(range, session.RatingRange);
        Assert.InRange(session.StartedAt, start, DateTimeOffset.UtcNow);
    }

    [Fact]
    public void Create_WithEmptyOrderId_ShouldThrowExpectedError()
    {
        var exception = Assert.Throws<DomainException>(() => BoostSessionEntity.Create(Guid.Empty, ValidRange()));

        Assert.Equal(BoostSessionErrors.InvalidOrderId, exception.Error);
    }

    [Fact]
    public void Create_WithNullRatingRange_ShouldThrowExpectedError()
    {
        var exception = Assert.Throws<DomainException>(() => BoostSessionEntity.Create(Guid.NewGuid(), null!));

        Assert.Equal(BoostSessionErrors.InvalidRatingRange, exception.Error);
    }

    private static RatingRange ValidRange() => RatingRange.Create(
        RatingValue.Create(1, UnitId), RatingValue.Create(5, UnitId));
}
