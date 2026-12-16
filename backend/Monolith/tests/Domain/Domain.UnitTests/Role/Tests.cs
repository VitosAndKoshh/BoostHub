using Core.Domain.Account;
using Core.Domain.Role;

namespace Domain.UnitTests.Entities.Role;

public class Tests
{
    [Fact]
    public void Create_ShouldInitializeRoleName()
    {
        var role = RoleEntity.Create(AccountRole.Booster);

        Assert.NotEqual(Guid.Empty, role.Id);
        Assert.Equal(AccountRole.Booster, role.Name);
    }
}
