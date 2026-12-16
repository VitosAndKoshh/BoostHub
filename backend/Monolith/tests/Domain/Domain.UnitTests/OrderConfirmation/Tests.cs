using Core.Domain.Abstractions;
using Core.Domain.Order;

namespace Domain.UnitTests.Entities.OrderConfirmation;

public class Tests
{
    [Fact]
    public void Create_ShouldInitializeUnconfirmedEntity()
    {
        var orderId = Guid.NewGuid();
        var start = DateTimeOffset.UtcNow;

        var confirmation = OrderConfirmationEntity.Create(orderId);

        Assert.NotEqual(Guid.Empty, confirmation.Id);
        Assert.Equal(orderId, confirmation.OrderId);
        Assert.False(confirmation.IsConfirmed);
        Assert.Null(confirmation.BoosterConfirmedAt);
        Assert.Null(confirmation.CustomerConfirmedAt);
        Assert.InRange(confirmation.CreatedAt, start, DateTimeOffset.UtcNow);
    }

    [Fact]
    public void Create_WithEmptyOrderId_ShouldThrowExpectedError()
    {
        var exception = Assert.Throws<DomainException>(() => OrderConfirmationEntity.Create(Guid.Empty));

        Assert.Equal(OrderErrors.InvalidOrderId, exception.Error);
    }

    [Fact]
    public void ConfirmByBooster_ShouldSetTimestamp()
    {
        var confirmation = OrderConfirmationEntity.Create(Guid.NewGuid());

        confirmation.ConfirmByBooster();

        Assert.NotNull(confirmation.BoosterConfirmedAt);
        Assert.False(confirmation.IsConfirmed);
    }

    [Fact]
    public void ConfirmByCustomer_ShouldSetTimestamp()
    {
        var confirmation = OrderConfirmationEntity.Create(Guid.NewGuid());

        confirmation.ConfirmByCustomer();

        Assert.NotNull(confirmation.CustomerConfirmedAt);
        Assert.False(confirmation.IsConfirmed);
    }

    [Fact]
    public void BothConfirmations_ShouldMarkEntityConfirmed()
    {
        var confirmation = OrderConfirmationEntity.Create(Guid.NewGuid());
        confirmation.ConfirmByBooster();

        confirmation.ConfirmByCustomer();

        Assert.True(confirmation.IsConfirmed);
    }

    [Fact]
    public void RepeatingBoosterConfirmation_ShouldThrowExpectedError()
    {
        var confirmation = OrderConfirmationEntity.Create(Guid.NewGuid());
        confirmation.ConfirmByBooster();

        var exception = Assert.Throws<DomainException>(() => confirmation.ConfirmByBooster());

        Assert.Equal(OrderErrors.BoosterAlreadyConfirmed, exception.Error);
    }

    [Fact]
    public void RepeatingCustomerConfirmation_ShouldThrowExpectedError()
    {
        var confirmation = OrderConfirmationEntity.Create(Guid.NewGuid());
        confirmation.ConfirmByCustomer();

        var exception = Assert.Throws<DomainException>(() => confirmation.ConfirmByCustomer());

        Assert.Equal(OrderErrors.CustomerAlreadyConfirmed, exception.Error);
    }
}
