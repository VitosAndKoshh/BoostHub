using Core.Abstractions.Primitives;

namespace Core.Domain.Errors.BoostSession;

public sealed class BoostSessionCodes
{
    public static readonly ErrorCode InvalidOrderId = new("boost-session.invalid-order-id");
    public static readonly ErrorCode InvalidRatingRange = new("boost-session.invalid-rating-range");
}