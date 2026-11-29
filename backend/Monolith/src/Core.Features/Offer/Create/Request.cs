namespace Core.Features.Offer.Create;

public sealed record Request(
    Guid BoostRequestId,
    decimal PriceAmount,
    string Description, 
    int MaxCompletionDuration
);