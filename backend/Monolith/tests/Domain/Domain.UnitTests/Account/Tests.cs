using Core.Domain.Abstractions;
using Core.Domain.Account;
using Core.Domain.ValueObjects;

namespace Domain.UnitTests.Entities.Account;

public class Tests
{
    [Fact]
    public void Create_ShouldInitializeAccountWithActiveStatusAndCurrentTimestamps()
    {
        var startTime = DateTimeOffset.UtcNow;

        var account = AccountEntity.Create();

        var endTime = DateTimeOffset.UtcNow;

        Assert.Equal(EntityStatus.Active, account.Status);

        Assert.InRange(account.CreatedAt, startTime, endTime);
        Assert.InRange(account.StatusChangedAt, startTime, endTime);
    }

    [Fact]
    public void Deactivate_ShouldChangeActiveAccountToDeactivated()
    {
        var account = AccountEntity.Create();

        account.Deactivate();

        Assert.Equal(EntityStatus.Deactivated, account.Status);
    }

    [Fact]
    public void Suspend_ShouldChangeActiveAccountToSuspended()
    {
        var account = AccountEntity.Create();

        account.Suspend();

        Assert.Equal(EntityStatus.Suspended, account.Status);
    }

    [Fact]
    public void Ban_ShouldChangeActiveAccountToBanned()
    {
        var account = AccountEntity.Create();

        account.Ban();

        Assert.Equal(EntityStatus.Banned, account.Status);
    }

    [Fact]
    public void Unban_ShouldRestoreBannedAccountToActive()
    {
        var account = AccountEntity.Create();
        account.Ban();

        account.Unban();

        Assert.Equal(EntityStatus.Active, account.Status);
    }

    [Fact]
    public void Restore_ShouldRestoreDeactivatedAccountToActive()
    {
        var account = AccountEntity.Create();
        account.Deactivate();

        account.Restore();

        Assert.Equal(EntityStatus.Active, account.Status);
    }

    [Fact]
    public void Unsuspend_ShouldRestoreSuspendedAccountToActive()
    {
        var account = AccountEntity.Create();
        account.Suspend();

        account.Unsuspend();

        Assert.Equal(EntityStatus.Active, account.Status);
    }

    [Fact]
    public void Deactivate_WhenAccountIsNotActive_ShouldThrowInvalidStatusTransition()
    {
        var account = AccountEntity.Create();
        account.Suspend();

        var exception = Assert.Throws<DomainException>(() => account.Deactivate());

        Assert.Equal(AccountErrors.InvalidStatusTransition, exception.Error);
    }

    [Fact]
    public void AddIdentity_ShouldAddIdentityToAccount()
    {
        var account = AccountEntity.Create();
        var identity = AccountIdentityEntity.Create(Guid.NewGuid(), IdentityProvider.Local, "external-id");

        account.AddIdentity(identity);

        Assert.Single(account.Identities);
        Assert.Same(identity, account.Identities.Single());
    }

    [Fact]
    public void AddIdentity_WithSameProvider_ShouldThrowConflict()
    {
        var account = AccountEntity.Create();
        account.AddIdentity(AccountIdentityEntity.Create(Guid.NewGuid(), IdentityProvider.Local, "first"));
        var duplicate = AccountIdentityEntity.Create(Guid.NewGuid(), IdentityProvider.Local, "second");

        var exception = Assert.Throws<DomainException>(() => account.AddIdentity(duplicate));

        Assert.Equal(AccountErrors.IdentityAlreadyExists, exception.Error);
    }

    [Fact]
    public void AddGamePlatformAccount_ShouldAddAccount()
    {
        var account = AccountEntity.Create();
        var platformAccount = GamePlatformAccountEntity.Create(
            Guid.NewGuid(), Guid.NewGuid(), "platform-user");

        account.AddGamePlatformAccount(platformAccount);

        Assert.Single(account.GamePlatformAccounts);
        Assert.Same(platformAccount, account.GamePlatformAccounts.Single());
    }

    [Fact]
    public void AddGamePlatformAccount_WithSamePlatformAccountId_ShouldThrowConflict()
    {
        var account = AccountEntity.Create();
        var accountId = Guid.NewGuid();
        account.AddGamePlatformAccount(GamePlatformAccountEntity.Create(
            Guid.NewGuid(), Guid.NewGuid(), accountId.ToString()));
        var duplicate = GamePlatformAccountEntity.Create(
            Guid.NewGuid(), Guid.NewGuid(), accountId.ToString());

        var exception = Assert.Throws<DomainException>(() => account.AddGamePlatformAccount(duplicate));

        Assert.Equal(AccountErrors.GamePlatformAccountAlreadyExists, exception.Error);
    }
}
