namespace Core.Features.Offer.Create;

public sealed record Command(
    Guid BoostRequestId,
    decimal PriceAmount,
    string Description, 
    int MaxCompletionDuration    
);