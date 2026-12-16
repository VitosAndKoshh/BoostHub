using Core.Domain.Abstractions;
using Core.Domain.Account;

namespace Domain.UnitTests.ValueObjects.Nickname;

public class Tests
{
    [Fact]
    public void Create_ShouldInitializeNicknameWithNicknameValue()
    {
        var nickname = Core.Domain.ValueObjects.Nickname.Create("nickname");

        Assert.Equal("nickname", nickname.Value);
    }

    [Fact]
    public void Create_ShouldThrowDomainException_WhenNicknameIsEmpty()
    {
        var exception = Assert.Throws<DomainException>(
            () => Core.Domain.ValueObjects.Nickname.Create(""));

        Assert.Equal(AccountErrors.InvalidNickname, exception.Error);
    }
}