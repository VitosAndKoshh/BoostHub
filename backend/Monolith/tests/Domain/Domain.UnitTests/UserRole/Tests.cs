using Core.Domain.Abstractions;
using Core.Domain.User;

namespace Domain.UnitTests.Entities.UserRole;

public class Tests
{
    [Fact]
    public void Create_ShouldInitializeUserRole()
    {
        var userId = Guid.NewGuid();
        var roleId = Guid.NewGuid();
        var start = DateTimeOffset.UtcNow;

        var userRole = UserRoleEntity.Create(userId, roleId);

        Assert.NotEqual(Guid.Empty, userRole.Id);
        Assert.Equal(userId, userRole.UserId);
        Assert.Equal(roleId, userRole.RoleId);
        Assert.InRange(userRole.GrantedAt, start, DateTimeOffset.UtcNow);
    }

    [Fact]
    public void Create_WithEmptyUserId_ShouldThrowExpectedError()
    {
        var exception = Assert.Throws<DomainException>(() =>
            UserRoleEntity.Create(Guid.Empty, Guid.NewGuid()));

        Assert.Equal(UserErrors.InvalidUserId, exception.Error);
    }

    [Fact]
    public void Create_WithEmptyRoleId_ShouldThrowExpectedError()
    {
        var exception = Assert.Throws<DomainException>(() =>
            UserRoleEntity.Create(Guid.NewGuid(), Guid.Empty));

        Assert.Equal(UserErrors.InvalidRoleId, exception.Error);
    }
}
