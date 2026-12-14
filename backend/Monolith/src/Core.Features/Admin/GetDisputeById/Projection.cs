using Core.Domain.Order;
using Core.Domain.ValueObjects;

namespace Core.Features.Admin.GetDisputeById;

public sealed record Projection(
    Guid DisputeId,
    OrderDisputeStatus DisputeStatus,
    DateTimeOffset DisputeCreatedAt,
    string Reason,
    Guid InitiatedByAccountId,

    OrderDisputeResolution? Resolution,
    DateTimeOffset? ResolvedAt,
    Guid? ResolvedByAccountId,

    Guid OrderId,
    OrderStatus OrderStatus,
    DateTimeOffset OrderCreatedAt,
    DateTimeOffset? StartedAt,
    DateTimeOffset? CompletedAt,
    DateTimeOffset? CancelledAt,
    Price AgreedPrice,
    MaxCompletionDuration MaxCompletionDuration,

    Guid CustomerId,
    string CustomerDisplayName,

    Guid BoosterId,
    string BoosterDisplayName);