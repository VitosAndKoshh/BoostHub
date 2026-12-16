using Core.Domain.Abstractions;
using Core.Domain.GameAccount;
using Core.Domain.ValueObjects.Rating;

namespace Domain.UnitTests.Entities.GameAccount;

public class Tests
{
    [Fact]
    public void Create_ShouldInitializeGameAccount()
    {
        var platformAccountId = Guid.NewGuid();
        var gameId = Guid.NewGuid();
        var rating = RatingValue.Create(10, Guid.NewGuid());
        var start = DateTimeOffset.UtcNow;

        var entity = GameAccountEntity.Create(platformAccountId, gameId, rating);

        Assert.NotEqual(Guid.Empty, entity.Id);
        Assert.Equal(platformAccountId, entity.GamePlatformAccountId);
        Assert.Equal(gameId, entity.GameId);
        Assert.Same(rating, entity.Rating);
        Assert.InRange(entity.UpdatedAt, start, DateTimeOffset.UtcNow);
    }

    [Fact]
    public void Create_WithEmptyPlatformAccountId_ShouldThrowExpectedError()
    {
        var exception = Assert.Throws<DomainException>(() =>
            GameAccountEntity.Create(Guid.Empty, Guid.NewGuid(), RatingValue.Create(1, Guid.NewGuid())));

        Assert.Equal(GameAccountErrors.InvalidPlatformAccountId, exception.Error);
    }

    [Fact]
    public void Create_WithEmptyGameId_ShouldThrowExpectedError()
    {
        var exception = Assert.Throws<DomainException>(() =>
            GameAccountEntity.Create(Guid.NewGuid(), Guid.Empty, RatingValue.Create(1, Guid.NewGuid())));

        Assert.Equal(GameAccountErrors.InvalidGameId, exception.Error);
    }

    [Fact]
    public void Create_WithNullRating_ShouldThrowExpectedError()
    {
        var exception = Assert.Throws<DomainException>(() =>
            GameAccountEntity.Create(Guid.NewGuid(), Guid.NewGuid(), null!));

        Assert.Equal(GameAccountErrors.InvalidRating, exception.Error);
    }
}
