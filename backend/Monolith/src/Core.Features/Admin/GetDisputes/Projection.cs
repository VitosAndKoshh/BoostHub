using Core.Domain.Enums;

namespace Core.Features.Admin.GetDisputes;

public sealed record Projection(
    Guid DisputeId,
    Guid OrderId,
    OrderStatus OrderStatus,
    OrderDisputeStatus DisputeStatus,
    DateTimeOffset CreatedAt,
    string Reason,
    Guid InitiatedByAccountId,
    string InitiatedByDisplayName,
    Guid CustomerId,
    string CustomerDisplayName,
    Guid BoosterId,
    string BoosterDisplayName,
    DisputeResolution? Resolution,
    DateTimeOffset? ResolvedAt,
    Guid? ResolvedByAccountId);
