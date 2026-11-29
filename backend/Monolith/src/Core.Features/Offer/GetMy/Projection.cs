using Core.Domain.Enums;

namespace Core.Features.Offer.GetMy;

public sealed record Projection(
    Guid Id,
    Guid BoostRequestId,
    decimal PriceAmount,
    string Description,
    int MaxCompletionDuration,
    OfferStatus Status,
    DateTimeOffset CreatedAt
);