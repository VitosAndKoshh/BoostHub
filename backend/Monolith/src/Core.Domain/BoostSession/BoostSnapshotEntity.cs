using Core.Domain.Abstractions;
using Core.Domain.ValueObjects;
using Core.Domain.ValueObjects.Rating;

namespace Core.Domain.BoostSession;

public sealed class BoostSnapshotEntity : EntityBase<Guid>
{
    // For EF Core
    private BoostSnapshotEntity()
    {
        Rating = null!;
    }

    private BoostSnapshotEntity(Guid sessionId, RatingValue rating)
    {
        SessionId = sessionId;
        Rating = rating;
        CreatedAt = DateTimeOffset.UtcNow;       
    }

    public Guid SessionId { get; init; }
    public RatingValue Rating { get; init; }
    public DateTimeOffset CreatedAt { get; init; }

    public static BoostSnapshotEntity Create(Guid orderId, RatingValue rating)
    {
        if (orderId == Guid.Empty)
            throw new DomainException(BoostSessionErrors.InvalidOrderId);

        if (rating is null)
            throw new DomainException(BoostSessionErrors.InvalidRating);

        return new BoostSnapshotEntity(orderId, rating);
    }
}
