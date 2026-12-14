using Core.Domain.BoostRequest;

namespace Core.Features.BoostRequest.GetById;

public sealed record Projection(
    Guid Id,
    Guid CustomerId,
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
