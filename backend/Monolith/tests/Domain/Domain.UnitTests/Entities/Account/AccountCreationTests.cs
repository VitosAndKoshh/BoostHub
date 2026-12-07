using Core.Domain.Entities;
using Core.Domain.Enums;

namespace Domain.UnitTests.Entities.Account;

public class AccountCreationTests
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
}