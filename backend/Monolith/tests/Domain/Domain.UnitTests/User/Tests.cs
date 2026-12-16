using Core.Domain.Abstractions;
using Core.Domain.User;

namespace Domain.UnitTests.Entities.User;

public class Tests
{
    [Fact]
    public void Create_ShouldTrimEmailAndInitializeTimestamp()
    {
        var start = DateTimeOffset.UtcNow;

        var user = UserEntity.Create(" email@example.com ", "hash");

        Assert.NotEqual(Guid.Empty, user.Id);
        Assert.Equal("email@example.com", user.Email);
        Assert.Equal("hash", user.PasswordHash);
        Assert.Empty(user.Roles);
        Assert.InRange(user.CreatedAt, start, DateTimeOffset.UtcNow);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Create_WithEmptyEmail_ShouldThrowExpectedError(string email)
    {
        var exception = Assert.Throws<DomainException>(() => UserEntity.Create(email, "hash"));

        Assert.Equal(UserErrors.InvalidEmail, exception.Error);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Create_WithEmptyPassword_ShouldThrowExpectedError(string password)
    {
        var exception = Assert.Throws<DomainException>(() => UserEntity.Create("email", password));

        Assert.Equal(UserErrors.InvalidPassword, exception.Error);
    }

    [Fact]
    public void AddRole_ShouldAddRoleWithUserId()
    {
        var user = UserEntity.Create("email", "hash");
        var roleId = Guid.NewGuid();

        user.AddRole(roleId);

        var role = Assert.Single(user.Roles);
        Assert.Equal(user.Id, role.UserId);
        Assert.Equal(roleId, role.RoleId);
        Assert.NotEqual(Guid.Empty, role.Id);
    }

    [Fact]
    public void AddRole_WithEmptyRoleId_ShouldThrowExpectedError()
    {
        var user = UserEntity.Create("email", "hash");

        var exception = Assert.Throws<DomainException>(() => user.AddRole(Guid.Empty));

        Assert.Equal(UserErrors.InvalidRoleId, exception.Error);
    }

    [Fact]
    public void AddRole_WithDuplicateRoleId_ShouldThrowExpectedError()
    {
        var user = UserEntity.Create("email", "hash");
        var roleId = Guid.NewGuid();
        user.AddRole(roleId);

        var exception = Assert.Throws<DomainException>(() => user.AddRole(roleId));

        Assert.Equal(UserErrors.RoleAlreadyAssigned, exception.Error);
    }
}
