using Core.Domain.Abstractions;
using Core.Domain.Game;

namespace Domain.UnitTests.Entities.Game;

public class Tests
{
    [Fact]
    public void Create_ShouldTrimCodeAndName()
    {
        var unitId = Guid.NewGuid();
        var game = GameEntity.Create(" code ", " Name ", unitId);

        Assert.NotEqual(Guid.Empty, game.Id);
        Assert.Equal("code", game.Code);
        Assert.Equal("Name", game.Name);
        Assert.Equal(unitId, game.UnitId);
    }

    [Theory]
    [InlineData("", "name")]
    [InlineData(" ", "name")]
    [InlineData("code", "")]
    [InlineData("code", " ")]
    public void Create_WithEmptyCodeOrName_ShouldThrowExpectedError(string code, string name)
    {
        var exception = Assert.Throws<DomainException>(() => GameEntity.Create(code, name, Guid.NewGuid()));

        Assert.Equal(
            string.IsNullOrWhiteSpace(code) ? GameErrors.InvalidCode : GameErrors.InvalidName,
            exception.Error);
    }

    [Fact]
    public void ChangeName_ShouldTrimAndUpdateName()
    {
        var game = GameEntity.Create("code", "old", Guid.NewGuid());

        game.ChangeName(" new ");

        Assert.Equal("new", game.Name);
    }

    [Fact]
    public void ChangeName_WithEmptyName_ShouldThrowExpectedError()
    {
        var game = GameEntity.Create("code", "name", Guid.NewGuid());

        var exception = Assert.Throws<DomainException>(() => game.ChangeName(" "));

        Assert.Equal(GameErrors.InvalidName, exception.Error);
    }

    [Fact]
    public void ChangeUnit_ShouldUpdateUnit()
    {
        var game = GameEntity.Create("code", "name", Guid.NewGuid());
        var unitId = Guid.NewGuid();

        game.ChangeUnit(unitId);

        Assert.Equal(unitId, game.UnitId);
    }
}
