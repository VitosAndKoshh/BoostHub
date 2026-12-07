using Core.Domain.Errors.Account;
using Core.Domain.Exceptions;
using Core.Domain.ValueObjects;

namespace Domain.UnitTests.ValueObjects;

public class NicknameTests
{
    [Fact]
    public void Create_ShouldInitializeNicknameWithNicknameValue()
    {
        var nickname = Nickname.Create("nickname");

        Assert.Equal("nickname", nickname.Value);
    }

    [Fact]
    public void Create_ShouldThrowDomainException_WhenNicknameIsEmpty()
    {
        var exception = Assert.Throws<DomainException>(
            () => Nickname.Create(""));

        Assert.Equal(AccountErrors.InvalidNickname, exception.Error);
    }
}