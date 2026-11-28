namespace Core.Features.BoostRequest.Create;

public sealed class Request(
    Guid GameId,
    decimal Amount,
    int CurrentRating,
    int TargetRating,
    string Description,
    int MaxCompletionDurationHours
);