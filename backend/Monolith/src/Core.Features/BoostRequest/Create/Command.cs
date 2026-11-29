namespace Core.Features.BoostRequest.Create;

public sealed record Command(
    Guid GameId,
    decimal Amount,
    int CurrentRating,
    int TargetRating,
    string Description,
    int MaxCompletionDurationHours
);