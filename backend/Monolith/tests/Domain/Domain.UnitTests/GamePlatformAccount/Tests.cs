using Core.Domain.Abstractions;
using Core.Domain.Account;

namespace Domain.UnitTests.Entities.GamePlatformAccount;

public class Tests
{
    [Fact]
    public void Create_ShouldInitializeAndPreservePlatformAccountId()
    {
        var accountId = Guid.NewGuid();
        var platformId = Guid.NewGuid();
        var entity = GamePlatformAccountEntity.Create(accountId, platformId, " platform-user ");

        Assert.NotEqual(Guid.Empty, entity.Id);
        Assert.Equal(accountId, entity.AccountId);
        Assert.Equal(platformId, entity.GamePlatformId);
        Assert.Equal("platform-user", entity.PlatformAccountId);
    }

    [Fact]
    public void Create_WithEmptyAccountId_ShouldThrowExpectedError()
    {
        var exception = Assert.Throws<DomainException>(() =>
            GamePlatformAccountEntity.Create(Guid.Empty, Guid.NewGuid(), "id"));

        Assert.Equal(AccountErrors.InvalidAccountId, exception.Error);
    }

    [Fact]
    public void Create_WithEmptyPlatformId_ShouldThrowExpectedError()
    {
        var exception = Assert.Throws<DomainException>(() =>
            GamePlatformAccountEntity.Create(Guid.NewGuid(), Guid.Empty, "id"));

        Assert.Equal(AccountErrors.InvalidGamePlatformId, exception.Error);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Create_WithEmptyPlatformAccountId_ShouldThrowExpectedError(string platformAccountId)
    {
        var exception = Assert.Throws<DomainException>(() =>
            GamePlatformAccountEntity.Create(Guid.NewGuid(), Guid.NewGuid(), platformAccountId));

        Assert.Equal(AccountErrors.InvalidGamePlatformAccountId, exception.Error);
    }
}
