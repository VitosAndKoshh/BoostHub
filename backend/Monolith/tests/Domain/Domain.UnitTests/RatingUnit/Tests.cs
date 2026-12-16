using Core.Domain.RatingUnit;

namespace Domain.UnitTests.Entities.RatingUnit;

public class Tests
{
    [Fact]
    public void Create_ShouldInitializeName()
    {
        var entity = RatingUnitEntity.Create("MMR");

        Assert.NotEqual(Guid.Empty, entity.Id);
        Assert.Equal("MMR", entity.Name);
    }
}
