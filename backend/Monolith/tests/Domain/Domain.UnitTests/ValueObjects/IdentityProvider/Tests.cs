using Core.Domain.Abstractions;
using Core.Domain.Account;
using Core.Domain.ValueObjects;
using Provider = Core.Domain.ValueObjects.IdentityProvider;

namespace Domain.UnitTests.ValueObjects.IdentityProvider;

public class Tests
{
    [Theory]
    [InlineData("Local")]
    [InlineData("local")]
    [InlineData("LOCAL")]
    public void From_LocalProvider_ShouldReturnLocalInstance(string provider)
    {
        var result = Provider.From(provider);

        Assert.Same(Provider.Local, result);
        Assert.Equal("Local", result.Provider);
    }

    [Fact]
    public void From_UnknownProvider_ShouldThrowExpectedError()
    {
        var exception = Assert.Throws<DomainException>(() => Provider.From("Unknown"));

        Assert.Equal(AccountErrors.InvalidIdentityProvider, exception.Error);
    }

    [Fact]
    public void EqualProviders_ShouldBeEqual()
    {
        var first = Provider.From("Local");
        var second = Provider.From("local");

        Assert.Equal(first, second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }
}
