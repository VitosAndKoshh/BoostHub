using Core.Domain.Abstractions;

namespace Core.Domain.Order;

public sealed class OrderDisputeEntity : EntityBase<Guid>
{
    // For EF Core
    private OrderDisputeEntity()
    {
        Reason = null!;
    }

    private OrderDisputeEntity(
        Guid orderId,
        Guid initiatedByAccountId,
        string reason)
    {
        OrderId = orderId;
        InitiatedByAccountId = initiatedByAccountId;
        Reason = reason;
        CreatedAt = DateTimeOffset.UtcNow;
        Status = OrderDisputeStatus.Pending;
    }

    public Guid OrderId { get; private set; }

    public Guid InitiatedByAccountId { get; private set; }

    public string Reason { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public OrderDisputeStatus Status { get; private set; }

    public DateTimeOffset? ResolvedAt { get; private set; }

    public Guid? ResolvedByAccountId { get; private set; }

    public OrderDisputeResolution? Resolution { get; private set; }

    public static OrderDisputeEntity Create(
        Guid orderId,
        Guid initiatedByAccountId,
        string reason)
    {
        if (orderId == Guid.Empty)
            throw new DomainException(OrderErrors.InvalidOrderId);

        if (initiatedByAccountId == Guid.Empty)
            throw new DomainException(OrderErrors.InvalidInitiatedByAccountId);

        if (string.IsNullOrWhiteSpace(reason))
            throw new DomainException(OrderErrors.InvalidReason);

        return new OrderDisputeEntity(
            orderId,
            initiatedByAccountId,
            reason.Trim());
    }

    public void Resolve(
        Guid adminAccountId,
        OrderDisputeResolution resolution)
    {
        if (Status != OrderDisputeStatus.Pending)
            throw new DomainException(OrderErrors.AlreadyResolved);

        if (adminAccountId == Guid.Empty)
            throw new DomainException(OrderErrors.InvalidAdminAccountId);

        if (!Enum.IsDefined(resolution))
            throw new DomainException(OrderErrors.InvalidResolution);

        Resolution = resolution;
        ResolvedByAccountId = adminAccountId;
        ResolvedAt = DateTimeOffset.UtcNow;
        Status = OrderDisputeStatus.Resolved;
    }
}
