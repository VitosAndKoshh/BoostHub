using Core.Domain.Account;
using Core.Domain.Role;

namespace Domain.UnitTests.Entities.Role;

public class Tests
{
    [Fact]
    public void Create_ShouldInitializeRoleName()
    {
        var role = RoleEntity.Create(CommonAccountRole.Booster);

        Assert.NotEqual(Guid.Empty, role.Id);
        Assert.Equal(CommonAccountRole.Booster, role.Name);
    }
}
