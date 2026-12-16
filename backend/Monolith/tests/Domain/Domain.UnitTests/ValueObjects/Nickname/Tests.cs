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

    [Fact]
    public void EqualValues_ShouldBeEqualAndHaveSameHashCode()
    {
        var first = Core.Domain.ValueObjects.Nickname.Create("nickname");
        var second = Core.Domain.ValueObjects.Nickname.Create("nickname");

        Assert.Equal(first, second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void DifferentValues_ShouldNotBeEqual()
    {
        var first = Core.Domain.ValueObjects.Nickname.Create("first");
        var second = Core.Domain.ValueObjects.Nickname.Create("second");

        Assert.NotEqual(first, second);
        Assert.False(first.Equals(null));
        Assert.False(first.Equals("nickname"));
    }

    [Fact]
    public void ExplicitConversion_ShouldCreateNickname()
    {
        var nickname = (Core.Domain.ValueObjects.Nickname)"nickname";

        Assert.Equal("nickname", nickname.Value);
    }
}
