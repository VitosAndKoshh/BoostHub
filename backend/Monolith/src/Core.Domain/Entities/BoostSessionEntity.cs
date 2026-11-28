using Core.Domain.Errors.BoostSession;
using Core.Domain.Exceptions;
using Core.Domain.ValueObjects;

namespace Core.Domain.Entities;

public sealed class BoostSessionEntity : EntityBase<Guid>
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