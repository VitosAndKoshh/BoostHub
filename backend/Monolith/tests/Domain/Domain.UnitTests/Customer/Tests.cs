using Core.Domain.Abstractions;
using Core.Domain.Account;
using Core.Domain.Customer;
using Core.Domain.ValueObjects;

namespace Domain.UnitTests.Entities.Customer;

public class Tests
{
    [Fact]
    public void Create_ShouldInitializeActiveCustomer()
    {
        var accountId = Guid.NewGuid();
        var nickname = Nickname.Create("customer");
        var start = DateTimeOffset.UtcNow;

        var customer = CustomerEntity.Create(accountId, nickname);

        Assert.NotEqual(Guid.Empty, customer.Id);
        Assert.Equal(accountId, customer.AccountId);
        Assert.Same(nickname, customer.Nickname);
        Assert.Equal(EntityStatus.Active, customer.Status);
        Assert.InRange(customer.CreatedAt, start, DateTimeOffset.UtcNow);
        Assert.InRange(customer.StatusChangedAt, start, DateTimeOffset.UtcNow);
    }

    [Fact]
    public void Create_WithEmptyAccountId_ShouldThrowExpectedError()
    {
        var exception = Assert.Throws<DomainException>(() =>
            CustomerEntity.Create(Guid.Empty, Nickname.Create("customer")));

        Assert.Equal(CustomerErrors.InvalidAccountId, exception.Error);
    }

    [Fact]
    public void Create_WithNullNickname_ShouldThrowExpectedError()
    {
        var exception = Assert.Throws<DomainException>(() =>
            CustomerEntity.Create(Guid.NewGuid(), null!));

        Assert.Equal(AccountErrors.InvalidNickname, exception.Error);
    }

    [Fact]
    public void SuspendAndUnsuspend_ShouldChangeStatus()
    {
        var customer = CustomerEntity.Create(Guid.NewGuid(), Nickname.Create("customer"));

        customer.Suspend();
        Assert.Equal(EntityStatus.Suspended, customer.Status);

        customer.Unsuspend();
        Assert.Equal(EntityStatus.Active, customer.Status);
    }

    [Fact]
    public void BanAndUnban_ShouldChangeStatus()
    {
        var customer = CustomerEntity.Create(Guid.NewGuid(), Nickname.Create("customer"));

        customer.Ban();
        Assert.Equal(EntityStatus.Banned, customer.Status);

        customer.Unban();
        Assert.Equal(EntityStatus.Active, customer.Status);
    }

    [Fact]
    public void DeactivateAndRestore_ShouldChangeStatus()
    {
        var customer = CustomerEntity.Create(Guid.NewGuid(), Nickname.Create("customer"));

        customer.Deactivate();
        Assert.Equal(EntityStatus.Deactivated, customer.Status);

        customer.Restore();
        Assert.Equal(EntityStatus.Active, customer.Status);
    }

    [Fact]
    public void Suspend_WhenCustomerIsNotActive_ShouldThrowExpectedError()
    {
        var customer = CustomerEntity.Create(Guid.NewGuid(), Nickname.Create("customer"));
        customer.Ban();

        var exception = Assert.Throws<DomainException>(() => customer.Suspend());

        Assert.Equal(CustomerErrors.InvalidStatusTransition, exception.Error);
    }
}
