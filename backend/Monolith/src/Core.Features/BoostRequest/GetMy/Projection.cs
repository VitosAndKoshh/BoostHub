using Core.Domain.BoostRequest;

namespace Core.Features.BoostRequest.GetMy;

public sealed record Projection(
    Guid Id,
    Guid GameId,
    string GameName,
    decimal Amount,
    int CurrentRating,
    int TargetRating,
    string RatingUnit,
    string Description,
    TimeSpan MaxCompletionDuration,
    DateTimeOffset RequestedAt,
    BoostRequestStatus Status);
