using Core.Domain.Abstractions;
using Core.Domain.Booster;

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

    [Fact]
    public void EqualValues_ShouldBeEqualAndHaveSameHashCode()
    {
        var first = Core.Domain.ValueObjects.DiscordNickname.Create("nickname");
        var second = Core.Domain.ValueObjects.DiscordNickname.Create("nickname");

        Assert.Equal(first, second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void DifferentValues_ShouldNotBeEqual()
    {
        var first = Core.Domain.ValueObjects.DiscordNickname.Create("first");
        var second = Core.Domain.ValueObjects.DiscordNickname.Create("second");

        Assert.NotEqual(first, second);
        Assert.False(first.Equals(null));
        Assert.False(first.Equals("nickname"));
    }
}
