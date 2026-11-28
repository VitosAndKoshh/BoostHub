namespace Core.Features.Offer.GetByBoostRequest;

public sealed record Projection(
    Guid Id,
    decimal Amount,
    string Description,
    int MaxCompletionDuration
);