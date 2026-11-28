using Core.Domain.Errors.Game;
using Core.Domain.Exceptions;

namespace Core.Domain.Entities;

public sealed class GameEntity : EntityBase<Guid>
{
    // For EF Core
    private GameEntity()
    {
        Code = null!;
        Name = null!;
    }

    private GameEntity(string code, string name, Guid unitId)
    {
        Code = code;
        Name = name;
        UnitId = unitId;       
    }

    public string Name { get; private set; }
    public string Code { get; init; }
    public Guid UnitId { get; private set; }
    

    public static GameEntity Create(string code, string name, Guid unitId)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new DomainException(GameErrors.InvalidCode);

        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException(GameErrors.InvalidName);

        return new GameEntity(code.Trim(), name.Trim(), unitId);
    }

    public void ChangeName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException(GameErrors.InvalidName);
        Name = name.Trim();
    }
    
    public void ChangeUnit(Guid unitId)
    {
        UnitId = unitId;
    }
}
