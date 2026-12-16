using Core.Domain.Abstractions;

namespace Core.Domain.Order;

public sealed class OrderConfirmationEntity : EntityBase<Guid>
{
    // For EF Core
    private OrderConfirmationEntity()
    {
    }

    private OrderConfirmationEntity(Guid orderId)
    {
        OrderId = orderId;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public Guid OrderId { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? BoosterConfirmedAt { get; private set; }

    public DateTimeOffset? CustomerConfirmedAt { get; private set; }

    public static OrderConfirmationEntity Create(Guid orderId)
    {
        if (orderId == Guid.Empty)
            throw new DomainException(OrderErrors.InvalidOrderId);

        return new OrderConfirmationEntity(orderId);
    }

    public void ConfirmByBooster()
    {
        if (BoosterConfirmedAt.HasValue)
            throw new DomainException(OrderErrors.BoosterAlreadyConfirmed);

        BoosterConfirmedAt = DateTimeOffset.UtcNow;
    }

    public void ConfirmByCustomer()
    {
        if (CustomerConfirmedAt.HasValue)
            throw new DomainException(OrderErrors.CustomerAlreadyConfirmed);

        CustomerConfirmedAt = DateTimeOffset.UtcNow;
    }

    public bool IsConfirmed =>
        BoosterConfirmedAt.HasValue &&
        CustomerConfirmedAt.HasValue;
}