using Core.Domain.Enums;
using Core.Domain.Errors.Order;
using Core.Domain.Exceptions;
using Core.Domain.ValueObjects;

namespace Core.Domain.Entities;

public sealed class OrderEntity : EntityBase<Guid>
{
    // For EF Core
    private OrderEntity()
    {
        AgreedPrice = null!;
        MaxCompletionDuration = null!;
    }

    private OrderEntity(
        Guid offerId,
        Guid customerId,
        Guid boosterId,
        Price agreedPrice,
        MaxCompletionDuration maxCompletionDuration)
    {
        OfferId = offerId;
        CustomerId = customerId;
        BoosterId = boosterId;
        AgreedPrice = agreedPrice;
        MaxCompletionDuration = maxCompletionDuration;
        CreatedAt = DateTimeOffset.UtcNow;
        Status = OrderStatus.InProgress;
    }

    public Guid OfferId { get; init; }
    public Guid CustomerId { get; init; }
    public Guid BoosterId { get; init; }
    
    public Price AgreedPrice { get; init; }
    public MaxCompletionDuration MaxCompletionDuration { get; init; }
    
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset? StartedAt { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }
    public DateTimeOffset? CancelledAt { get; private set; }

    public OrderStatus Status { get; private set; }

    public static OrderEntity Create(
        Guid offerId,
        Guid customerId,
        Guid boosterId,
        Price agreedPrice,
        MaxCompletionDuration maxCompletionDuration)
    {
        if (offerId == Guid.Empty)
            throw new DomainException(OrderErrors.InvalidOfferId);

        if (customerId == Guid.Empty)
            throw new DomainException(OrderErrors.InvalidCustomerId);

        if (boosterId == Guid.Empty)
            throw new DomainException(OrderErrors.InvalidBoosterId);

        if (agreedPrice is null)
            throw new DomainException(OrderErrors.InvalidAgreedPrice);

        if (maxCompletionDuration is null)
            throw new DomainException(OrderErrors.InvalidMaxCompletionDuration);

        return new OrderEntity(
            offerId,
            customerId,
            boosterId,
            agreedPrice,
            maxCompletionDuration);
    }
    
    public void Start()
    {
        EnsureStatus(OrderStatus.AwaitingPayment);

        StartedAt = DateTimeOffset.UtcNow;
        Status = OrderStatus.InProgress;
    }

    public void RaiseDispute()
    {
        if (Status is not OrderStatus.InProgress)
            throw new DomainException(OrderErrors.InvalidStatusTransition);
        
        Status = OrderStatus.Disputed;
    }

    public void Complete()
    {
        if (Status is not OrderStatus.InProgress)
            throw new DomainException(OrderErrors.InvalidStatusTransition);
        
        CompletedAt = DateTimeOffset.UtcNow;
        Status = OrderStatus.Completed;
    }
    
    public void ResolveDisputeAsCompleted()
    {
        EnsureStatus(OrderStatus.Disputed);

        CompletedAt = DateTimeOffset.UtcNow;
        Status = OrderStatus.Completed;
    }

    public void Cancel()
    {
        if (Status is not OrderStatus.AwaitingPayment)
            throw new DomainException(OrderErrors.InvalidStatusTransition);
        
        CancelledAt = DateTimeOffset.UtcNow;
        Status = OrderStatus.Cancelled;
    }

    public void ResolveDisputeAsCancelled()
    {
        EnsureStatus(OrderStatus.Disputed);
        
        CancelledAt = DateTimeOffset.UtcNow;
        Status = OrderStatus.Cancelled;   
    }
    
    public void EnsureCanConfirmCompletion()
    {
        if (Status is not OrderStatus.InProgress)
            throw new DomainException(OrderErrors.InvalidStatusTransition);
    }
    
    private void EnsureStatus(OrderStatus expectedStatus)
    {
        if (Status != expectedStatus)
            throw new DomainException(OrderErrors.InvalidStatusTransition);
    }
}
