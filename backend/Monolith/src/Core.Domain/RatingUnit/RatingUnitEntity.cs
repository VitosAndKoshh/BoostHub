using Core.Domain.Abstractions;

namespace Core.Domain.RatingUnit;

public sealed class RatingUnitEntity : AggregateRootBase<Guid>
{
    // For EF Core
    private RatingUnitEntity(){}

    private RatingUnitEntity(string name)
    {
        Name = name;
    }
    
    public string Name { get; init; }

    public static RatingUnitEntity Create(string name)
    {
        return new RatingUnitEntity(name);
    }
}