using Core.Domain.Abstractions;
using Core.Domain.ValueObjects;
using DomainPrice = Core.Domain.ValueObjects.Price;

namespace Domain.UnitTests.ValueObjects.Price;

public class Tests
{
    [Theory]
    [InlineData(0)]
    [InlineData(10.5)]
    public void Create_WithNonNegativeAmount_ShouldInitializePrice(decimal amount)
    {
        var price = DomainPrice.Create(amount);

        Assert.Equal(amount, price.Amount);
    }

    [Fact]
    public void Create_WithNegativeAmount_ShouldThrowExpectedError()
    {
        var exception = Assert.Throws<DomainException>(() => DomainPrice.Create(-0.01m));

        Assert.Equal(PriceErrors.NegativeAmount, exception.Error);
    }

    [Fact]
    public void EqualAmounts_ShouldBeEqual()
    {
        var first = DomainPrice.Create(10);
        var second = DomainPrice.Create(10);

        Assert.Equal(first, second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }
}
