using Core.Domain.Abstractions;
using Core.Domain.Account;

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
}