using Core.Domain.Errors.Booster;
using Core.Domain.Exceptions;
using Core.Domain.ValueObjects;

namespace Domain.UnitTests.ValueObjects;

public class DiscordNicknameTests
{
    [Fact]
    public void Create_ShouldInitializeDiscordNicknameWithDiscordNicknameValue()
    {
        var nickname = DiscordNickname.Create("nickname");

        Assert.Equal("nickname", nickname.Nickname);
    }

    [Fact]
    public void Create_ShouldThrowDomainException_WhenDiscordNicknameIsEmpty()
    {
        var exception = Assert.Throws<DomainException>(
            () => DiscordNickname.Create(""));

        Assert.Equal(BoosterErrors.InvalidDiscordNickname, exception.Error);
    }
}