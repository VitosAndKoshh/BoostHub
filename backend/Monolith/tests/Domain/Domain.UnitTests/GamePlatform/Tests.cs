using Core.Domain.Abstractions;
using Core.Domain.GamePlatform;

namespace Domain.UnitTests.Entities.GamePlatform;

public class Tests
{
    [Fact]
    public void Create_ShouldTrimNameAndNormalizeCode()
    {
        var platform = GamePlatformEntity.Create(" Steam ", " PC ");

        Assert.NotEqual(Guid.Empty, platform.Id);
        Assert.Equal("Steam", platform.Name);
        Assert.Equal("pc", platform.Code);
    }

    [Theory]
    [InlineData("", "code")]
    [InlineData(" ", "code")]
    [InlineData("name", "")]
    [InlineData("name", " ")]
    public void Create_WithEmptyNameOrCode_ShouldThrowExpectedError(string name, string code)
    {
        var exception = Assert.Throws<DomainException>(() => GamePlatformEntity.Create(name, code));

        Assert.Equal(
            string.IsNullOrWhiteSpace(name)
                ? GamePlatformErrors.InvalidName
                : GamePlatformErrors.InvalidCode,
            exception.Error);
    }
}
