using Core.Abstractions.Primitives;

namespace Core.Domain.BoostSession;

public sealed class BoostSessionCodes
{
    public static readonly ErrorCode InvalidOrderId = new("boost-session.invalid-order-id");
    public static readonly ErrorCode InvalidRatingRange = new("boost-session.invalid-rating-range");
    public static readonly ErrorCode InvalidRating = new("boost-snapshot.invalid-rating");
    public static readonly ErrorCode InvalidCreatedAt = new("boost-snapshot.invalid-created-at");
}