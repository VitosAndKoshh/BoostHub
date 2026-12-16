using Core.Domain.BoostRequest;

namespace Core.Features.BoostRequest.Get;

public sealed record Projection(
    Guid Id,
    Guid CustomerId,
    Guid GameId,
    decimal Amount,
    int CurrentRating,
    int TargetRating,
    Guid RatingUnitId,
    string Description,
    TimeSpan MaxCompletionDuration,
    DateTimeOffset RequestedAt,
    BoostRequestStatus Status);
