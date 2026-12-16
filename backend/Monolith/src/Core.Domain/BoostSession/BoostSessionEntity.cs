using Core.Domain.Abstractions;
using Core.Domain.ValueObjects;
using Core.Domain.ValueObjects.Rating;

namespace Core.Domain.BoostSession;

public sealed class BoostSessionEntity : AggregateRootBase<Guid>
{
    // For EF Core
    private BoostSessionEntity()
    {
        RatingRange = null!;
    }

    private BoostSessionEntity(Guid orderId, RatingRange ratingRange)
    {
        OrderId = orderId;
        RatingRange = ratingRange;
        StartedAt = DateTimeOffset.UtcNow;      
    }
    
    public Guid OrderId { get; init; }
    public RatingRange RatingRange { get; init; }   
    public DateTimeOffset StartedAt { get; init; }   
    

    public static BoostSessionEntity Create(Guid orderId, RatingRange ratingRange)
    {
        if (orderId == Guid.Empty)
            throw new DomainException(BoostSessionErrors.InvalidOrderId);
        
        if (ratingRange is null)
            throw new DomainException(BoostSessionErrors.InvalidRatingRange);       
        
        return new BoostSessionEntity(orderId, ratingRange);       
    }
}