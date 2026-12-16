using Core.Abstractions.Primitives;

namespace Core.Domain.BoostSession;

public sealed class BoostSessionCodes
{
    public static readonly ErrorCode InvalidOrderId = new("boost-session.invalid-order-id");
    public static readonly ErrorCode InvalidRatingRange = new("boost-session.invalid-rating-range");
    public static readonly ErrorCode InvalidRating = new("boost-session.snapshot.invalid-rating");
    public static readonly ErrorCode InvalidCreatedAt = new("boost-session.snapshot.invalid-created-at");
}
