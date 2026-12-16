using Core.Domain.Abstractions;
using Core.Domain.Order;
using Core.Domain.ValueObjects;

namespace Domain.UnitTests.Entities.Order;

public class Tests
{
    private static OrderEntity CreateOrder() => OrderEntity.Create(
        Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Price.Create(10),
        MaxCompletionDuration.Create(TimeSpan.FromHours(1)));

    [Fact]
    public void Create_ShouldInitializeInProgressOrder()
    {
        var order = CreateOrder();

        Assert.NotEqual(Guid.Empty, order.Id);
        Assert.Equal(OrderStatus.InProgress, order.Status);
        Assert.Null(order.StartedAt);
        Assert.Null(order.CompletedAt);
        Assert.Null(order.CancelledAt);
    }

    [Fact]
    public void Create_WithEmptyOfferId_ShouldThrowExpectedError()
    {
        var exception = Assert.Throws<DomainException>(() => OrderEntity.Create(
            Guid.Empty, Guid.NewGuid(), Guid.NewGuid(), Price.Create(1),
            MaxCompletionDuration.Create(TimeSpan.FromHours(1))));

        Assert.Equal(OrderErrors.InvalidOfferId, exception.Error);
    }

    [Fact]
    public void Create_WithEmptyCustomerId_ShouldThrowExpectedError()
    {
        var exception = Assert.Throws<DomainException>(() => OrderEntity.Create(
            Guid.NewGuid(), Guid.Empty, Guid.NewGuid(), Price.Create(1),
            MaxCompletionDuration.Create(TimeSpan.FromHours(1))));

        Assert.Equal(OrderErrors.InvalidCustomerId, exception.Error);
    }

    [Fact]
    public void Create_WithEmptyBoosterId_ShouldThrowExpectedError()
    {
        var exception = Assert.Throws<DomainException>(() => OrderEntity.Create(
            Guid.NewGuid(), Guid.NewGuid(), Guid.Empty, Price.Create(1),
            MaxCompletionDuration.Create(TimeSpan.FromHours(1))));

        Assert.Equal(OrderErrors.InvalidBoosterId, exception.Error);
    }

    [Fact]
    public void Create_WithNullPrice_ShouldThrowExpectedError()
    {
        var exception = Assert.Throws<DomainException>(() => OrderEntity.Create(
            Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), null!,
            MaxCompletionDuration.Create(TimeSpan.FromHours(1))));

        Assert.Equal(OrderErrors.InvalidAgreedPrice, exception.Error);
    }

    [Fact]
    public void Create_WithNullDuration_ShouldThrowExpectedError()
    {
        var exception = Assert.Throws<DomainException>(() => OrderEntity.Create(
            Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Price.Create(1), null!));

        Assert.Equal(OrderErrors.InvalidMaxCompletionDuration, exception.Error);
    }

    [Fact]
    public void RaiseDispute_ShouldChangeInProgressOrderToDisputed()
    {
        var order = CreateOrder();

        order.RaiseDispute();

        Assert.Equal(OrderStatus.Disputed, order.Status);
    }

    [Fact]
    public void Complete_ShouldSetCompletionTimestampAndStatus()
    {
        var order = CreateOrder();

        order.Complete();

        Assert.Equal(OrderStatus.Completed, order.Status);
        Assert.NotNull(order.CompletedAt);
    }

    [Fact]
    public void ResolveDisputeAsCompleted_ShouldCompleteDisputedOrder()
    {
        var order = CreateOrder();
        order.RaiseDispute();

        order.ResolveDisputeAsCompleted();

        Assert.Equal(OrderStatus.Completed, order.Status);
        Assert.NotNull(order.CompletedAt);
    }

    [Fact]
    public void ResolveDisputeAsCancelled_ShouldCancelDisputedOrder()
    {
        var order = CreateOrder();
        order.RaiseDispute();

        order.ResolveDisputeAsCancelled();

        Assert.Equal(OrderStatus.Cancelled, order.Status);
        Assert.NotNull(order.CancelledAt);
    }

    [Fact]
    public void EnsureCanConfirmCompletion_ShouldAllowInProgressOrder()
    {
        var order = CreateOrder();

        order.EnsureCanConfirmCompletion();
    }

    [Fact]
    public void StartAndCancel_FromFactoryState_ShouldThrowInvalidStatusTransition()
    {
        var startException = Assert.Throws<DomainException>(() => CreateOrder().Start());
        var cancelException = Assert.Throws<DomainException>(() => CreateOrder().Cancel());

        Assert.Equal(OrderErrors.InvalidStatusTransition, startException.Error);
        Assert.Equal(OrderErrors.InvalidStatusTransition, cancelException.Error);
    }

    [Fact]
    public void Complete_AfterDispute_ShouldThrowInvalidStatusTransition()
    {
        var order = CreateOrder();
        order.RaiseDispute();

        var exception = Assert.Throws<DomainException>(() => order.Complete());

        Assert.Equal(OrderErrors.InvalidStatusTransition, exception.Error);
    }
}
