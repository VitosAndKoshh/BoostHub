using Core.Domain.Abstractions;
using Core.Domain.ValueObjects;
using Core.Domain.ValueObjects.Rating;

namespace Core.Domain.GameAccount;

public sealed class GameAccountEntity : AggregateRootBase<Guid>
{
    // For EF Core
    private GameAccountEntity(){}

    private GameAccountEntity(Guid gamePlatformAccountId, Guid gameId, RatingValue rating)
    {
        GamePlatformAccountId = gamePlatformAccountId;
        GameId = gameId; 
        Rating = rating;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
    
    public Guid GamePlatformAccountId { get; init; }
    public Guid GameId { get; init; }
    public RatingValue Rating { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }

    public static GameAccountEntity Create(Guid gamePlatformAccountId, Guid gameId, RatingValue rating)
    {
        if (gamePlatformAccountId == Guid.Empty)
            throw new DomainException(GameAccountErrors.InvalidPlatformAccountId);
        
        if (gameId == Guid.Empty)
            throw new DomainException(GameAccountErrors.InvalidGameId);

        if (rating is null)
            throw new DomainException(GameAccountErrors.InvalidRating);
        
        return new GameAccountEntity(gamePlatformAccountId, gameId, rating);
    }
}