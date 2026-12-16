using Core.Domain.Abstractions;
using Core.Domain.Order;

namespace Domain.UnitTests.Entities.OrderDispute;

public class Tests
{
    [Fact]
    public void Create_ShouldInitializePendingDisputeAndTrimReason()
    {
        var dispute = OrderDisputeEntity.Create(Guid.NewGuid(), Guid.NewGuid(), " reason ");

        Assert.NotEqual(Guid.Empty, dispute.Id);
        Assert.Equal("reason", dispute.Reason);
        Assert.Equal(OrderDisputeStatus.Pending, dispute.Status);
        Assert.Null(dispute.ResolvedAt);
        Assert.Null(dispute.ResolvedByAccountId);
        Assert.Null(dispute.Resolution);
    }

    [Fact]
    public void Create_WithEmptyOrderId_ShouldThrowExpectedError()
    {
        var exception = Assert.Throws<DomainException>(() =>
            OrderDisputeEntity.Create(Guid.Empty, Guid.NewGuid(), "reason"));

        Assert.Equal(OrderErrors.InvalidOrderId, exception.Error);
    }

    [Fact]
    public void Create_WithEmptyInitiatingAccountId_ShouldThrowExpectedError()
    {
        var exception = Assert.Throws<DomainException>(() =>
            OrderDisputeEntity.Create(Guid.NewGuid(), Guid.Empty, "reason"));

        Assert.Equal(OrderErrors.InvalidInitiatedByAccountId, exception.Error);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Create_WithEmptyReason_ShouldThrowExpectedError(string reason)
    {
        var exception = Assert.Throws<DomainException>(() =>
            OrderDisputeEntity.Create(Guid.NewGuid(), Guid.NewGuid(), reason));

        Assert.Equal(OrderErrors.InvalidReason, exception.Error);
    }

    [Theory]
    [InlineData(OrderDisputeResolution.CompleteOrder)]
    [InlineData(OrderDisputeResolution.CancelOrder)]
    public void Resolve_ShouldSetResolutionAndResolvedState(OrderDisputeResolution resolution)
    {
        var adminId = Guid.NewGuid();
        var dispute = OrderDisputeEntity.Create(Guid.NewGuid(), Guid.NewGuid(), "reason");

        dispute.Resolve(adminId, resolution);

        Assert.Equal(OrderDisputeStatus.Resolved, dispute.Status);
        Assert.Equal(adminId, dispute.ResolvedByAccountId);
        Assert.Equal(resolution, dispute.Resolution);
        Assert.NotNull(dispute.ResolvedAt);
    }

    [Fact]
    public void Resolve_WithEmptyAdminId_ShouldThrowExpectedError()
    {
        var dispute = OrderDisputeEntity.Create(Guid.NewGuid(), Guid.NewGuid(), "reason");

        var exception = Assert.Throws<DomainException>(() =>
            dispute.Resolve(Guid.Empty, OrderDisputeResolution.CompleteOrder));

        Assert.Equal(OrderErrors.InvalidAdminAccountId, exception.Error);
    }

    [Fact]
    public void Resolve_WithUndefinedResolution_ShouldThrowExpectedError()
    {
        var dispute = OrderDisputeEntity.Create(Guid.NewGuid(), Guid.NewGuid(), "reason");

        var exception = Assert.Throws<DomainException>(() =>
            dispute.Resolve(Guid.NewGuid(), (OrderDisputeResolution)99));

        Assert.Equal(OrderErrors.InvalidResolution, exception.Error);
    }

    [Fact]
    public void Resolve_AfterResolution_ShouldThrowExpectedError()
    {
        var dispute = OrderDisputeEntity.Create(Guid.NewGuid(), Guid.NewGuid(), "reason");
        dispute.Resolve(Guid.NewGuid(), OrderDisputeResolution.CancelOrder);

        var exception = Assert.Throws<DomainException>(() =>
            dispute.Resolve(Guid.NewGuid(), OrderDisputeResolution.CompleteOrder));

        Assert.Equal(OrderErrors.AlreadyResolved, exception.Error);
    }
}
