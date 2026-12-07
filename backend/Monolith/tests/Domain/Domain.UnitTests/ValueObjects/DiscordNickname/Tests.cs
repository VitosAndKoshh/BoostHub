using Core.Domain.Errors.Booster;
using Core.Domain.Exceptions;

namespace Domain.UnitTests.ValueObjects.DiscordNickname;

public class Tests
{
    [Fact]
    public void Create_ShouldInitializeDiscordNicknameWithDiscordNicknameValue()
    {
        var nickname = Core.Domain.ValueObjects.DiscordNickname.Create("nickname");

        Assert.Equal("nickname", nickname.Nickname);
    }

    [Fact]
    public void Create_ShouldThrowDomainException_WhenDiscordNicknameIsEmpty()
    {
        var exception = Assert.Throws<DomainException>(
            () => Core.Domain.ValueObjects.DiscordNickname.Create(""));

        Assert.Equal(BoosterErrors.InvalidDiscordNickname, exception.Error);
    }
}