using Core.Domain.Abstractions;
using Core.Domain.Account;
using Core.Domain.ValueObjects;

namespace Domain.UnitTests.Entities.AccountIdentity;

public class Tests
{
    [Fact]
    public void Create_ShouldInitializeIdentity()
    {
        var accountId = Guid.NewGuid();
        var identity = AccountIdentityEntity.Create(accountId, IdentityProvider.Local, " external-id ");

        Assert.NotEqual(Guid.Empty, identity.Id);
        Assert.Equal(accountId, identity.AccountId);
        Assert.Same(IdentityProvider.Local, identity.IdentityProvider);
        Assert.Equal(" external-id ", identity.IdentityId);
    }

    [Fact]
    public void Create_WithEmptyAccountId_ShouldThrowExpectedError()
    {
        var exception = Assert.Throws<DomainException>(() =>
            AccountIdentityEntity.Create(Guid.Empty, IdentityProvider.Local, "id"));

        Assert.Equal(AccountErrors.InvalidAccountId, exception.Error);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Create_WithEmptyIdentityId_ShouldThrowExpectedError(string identityId)
    {
        var exception = Assert.Throws<DomainException>(() =>
            AccountIdentityEntity.Create(Guid.NewGuid(), IdentityProvider.Local, identityId));

        Assert.Equal(AccountErrors.InvalidIdentityId, exception.Error);
    }
}
