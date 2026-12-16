using Core.Domain.Abstractions;
using Core.Domain.Wallet;

namespace Domain.UnitTests.Entities.Wallet;

public class Tests
{
    [Fact]
    public void Create_ShouldInitializeZeroBalance()
    {
        var accountId = Guid.NewGuid();
        var start = DateTimeOffset.UtcNow;

        var wallet = WalletEntity.Create(accountId);

        Assert.NotEqual(Guid.Empty, wallet.Id);
        Assert.Equal(accountId, wallet.AccountId);
        Assert.Equal(0m, wallet.Balance);
        Assert.InRange(wallet.CreatedAt, start, DateTimeOffset.UtcNow);
    }

    [Fact]
    public void Create_WithEmptyAccountId_ShouldThrowExpectedError()
    {
        var exception = Assert.Throws<DomainException>(() => WalletEntity.Create(Guid.Empty));

        Assert.Equal(WalletErrors.InvalidAccountId, exception.Error);
    }

    [Fact]
    public void Credit_ShouldIncreaseBalance()
    {
        var wallet = WalletEntity.Create(Guid.NewGuid());

        wallet.Credit(10m);

        Assert.Equal(10m, wallet.Balance);
    }

    [Fact]
    public void Debit_ShouldDecreaseBalance()
    {
        var wallet = WalletEntity.Create(Guid.NewGuid());
        wallet.Credit(10m);

        wallet.Debit(4m);

        Assert.Equal(6m, wallet.Balance);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Credit_WithNonPositiveAmount_ShouldThrowExpectedError(decimal amount)
    {
        var wallet = WalletEntity.Create(Guid.NewGuid());

        var exception = Assert.Throws<DomainException>(() => wallet.Credit(amount));

        Assert.Equal(WalletErrors.InvalidAmount, exception.Error);
    }

    [Fact]
    public void Debit_WithInsufficientFunds_ShouldThrowExpectedError()
    {
        var wallet = WalletEntity.Create(Guid.NewGuid());
        wallet.Credit(5m);

        var exception = Assert.Throws<DomainException>(() => wallet.Debit(6m));

        Assert.Equal(WalletErrors.InsufficientFunds, exception.Error);
    }

    [Fact]
    public void Credit_WhenBalanceWouldOverflow_ShouldThrowExpectedError()
    {
        var wallet = WalletEntity.Create(Guid.NewGuid());
        wallet.Credit(decimal.MaxValue);

        var exception = Assert.Throws<DomainException>(() => wallet.Credit(1m));

        Assert.Equal(WalletErrors.BalanceOverflow, exception.Error);
    }

    [Fact]
    public void Debit_WithNonPositiveAmount_ShouldThrowExpectedError()
    {
        var wallet = WalletEntity.Create(Guid.NewGuid());

        var exception = Assert.Throws<DomainException>(() => wallet.Debit(0m));

        Assert.Equal(WalletErrors.InvalidAmount, exception.Error);
    }
}
