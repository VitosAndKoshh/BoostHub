using Core.Domain.Abstractions;
using Core.Domain.BoostSession;
using Core.Domain.ValueObjects.Rating;

namespace Domain.UnitTests.Entities.BoostSnapshot;

public class Tests
{
    [Fact]
    public void Create_ShouldInitializeSnapshot()
    {
        var sessionId = Guid.NewGuid();
        var rating = RatingValue.Create(5, Guid.NewGuid());
        var start = DateTimeOffset.UtcNow;

        var snapshot = BoostSnapshotEntity.Create(sessionId, rating);

        Assert.NotEqual(Guid.Empty, snapshot.Id);
        Assert.Equal(sessionId, snapshot.SessionId);
        Assert.Same(rating, snapshot.Rating);
        Assert.InRange(snapshot.CreatedAt, start, DateTimeOffset.UtcNow);
    }

    [Fact]
    public void Create_WithEmptySessionId_ShouldThrowExpectedError()
    {
        var exception = Assert.Throws<DomainException>(() =>
            BoostSnapshotEntity.Create(Guid.Empty, RatingValue.Create(1, Guid.NewGuid())));

        Assert.Equal(BoostSessionErrors.InvalidOrderId, exception.Error);
    }

    [Fact]
    public void Create_WithNullRating_ShouldThrowExpectedError()
    {
        var exception = Assert.Throws<DomainException>(() =>
            BoostSnapshotEntity.Create(Guid.NewGuid(), null!));

        Assert.Equal(BoostSessionErrors.InvalidRating, exception.Error);
    }
}
