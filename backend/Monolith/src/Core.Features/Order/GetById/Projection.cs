using Core.Domain.Enums;

namespace Core.Features.Order.GetById;

public sealed record Projection(
    Guid Id,
    OrderStatus Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset? StartedAt,
    DateTimeOffset? DisputedAt,
    DateTimeOffset? CompletedAt,
    DateTimeOffset? CancelledAt,

    decimal AgreedPrice,
    int MaxCompletionDuration,

    Guid CustomerId,

    Guid BoosterId,
    string? BoosterDiscordUsername,

    DateTimeOffset? BoosterConfirmedAt,
    DateTimeOffset? CustomerConfirmedAt,
    string? DisputeReason);