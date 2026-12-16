using Core.Domain.Abstractions;
using Core.Domain.Account;
using Core.Domain.Booster;
using Core.Domain.ValueObjects;

namespace Domain.UnitTests.Entities.Booster;

public class Tests
{
    private static BoosterEntity CreateBooster() => BoosterEntity.Create(
        Guid.NewGuid(), Nickname.Create("nickname"), DiscordNickname.Create("discord"));

    [Fact]
    public void Create_ShouldInitializeActiveBooster()
    {
        var accountId = Guid.NewGuid();
        var nickname = Nickname.Create("nickname");
        var discordNickname = DiscordNickname.Create("discord");
        var start = DateTimeOffset.UtcNow;

        var booster = BoosterEntity.Create(accountId, nickname, discordNickname);

        Assert.NotEqual(Guid.Empty, booster.Id);
        Assert.Equal(accountId, booster.AccountId);
        Assert.Same(nickname, booster.Nickname);
        Assert.Same(discordNickname, booster.DiscordNickname);
        Assert.Equal(EntityStatus.Active, booster.Status);
        Assert.InRange(booster.CreatedAt, start, DateTimeOffset.UtcNow);
    }

    [Fact]
    public void Create_WithEmptyAccountId_ShouldThrowExpectedError()
    {
        var exception = Assert.Throws<DomainException>(() =>
            BoosterEntity.Create(Guid.Empty, Nickname.Create("n"), DiscordNickname.Create("d")));

        Assert.Equal(BoosterErrors.InvalidAccountId, exception.Error);
    }

    [Fact]
    public void Create_WithNullNickname_ShouldThrowExpectedError()
    {
        var exception = Assert.Throws<DomainException>(() =>
            BoosterEntity.Create(Guid.NewGuid(), null!, DiscordNickname.Create("d")));

        Assert.Equal(AccountErrors.InvalidNickname, exception.Error);
    }

    [Fact]
    public void Create_WithNullDiscordNickname_ShouldThrowExpectedError()
    {
        var exception = Assert.Throws<DomainException>(() =>
            BoosterEntity.Create(Guid.NewGuid(), Nickname.Create("n"), null!));

        Assert.Equal(BoosterErrors.InvalidDiscordNickname, exception.Error);
    }

    [Fact]
    public void SuspendAndUnsuspend_ShouldChangeStatus()
    {
        var booster = CreateBooster();

        booster.Suspend();
        Assert.Equal(EntityStatus.Suspended, booster.Status);

        booster.Unsuspend();
        Assert.Equal(EntityStatus.Active, booster.Status);
    }

    [Fact]
    public void BanAndUnban_ShouldChangeStatus()
    {
        var booster = CreateBooster();

        booster.Ban();
        Assert.Equal(EntityStatus.Banned, booster.Status);

        booster.Unban();
        Assert.Equal(EntityStatus.Active, booster.Status);
    }

    [Fact]
    public void DeactivateAndRestore_ShouldChangeStatus()
    {
        var booster = CreateBooster();

        booster.Deactivate();
        Assert.Equal(EntityStatus.Deactivated, booster.Status);

        booster.Restore();
        Assert.Equal(EntityStatus.Active, booster.Status);
    }

    [Fact]
    public void Suspend_WhenBoosterIsNotActive_ShouldThrowExpectedError()
    {
        var booster = CreateBooster();
        booster.Ban();

        var exception = Assert.Throws<DomainException>(() => booster.Suspend());

        Assert.Equal(BoosterErrors.InvalidStatusTransition, exception.Error);
    }
}
