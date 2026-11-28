using Core.Domain.Errors.GamePlatform;
using Core.Domain.Exceptions;

namespace Core.Domain.Entities;

public sealed class GamePlatformEntity : EntityBase<Guid>
{
    // For EF Core
    private GamePlatformEntity(){}

    private GamePlatformEntity(string name, string code)
    {
        Name = name;
        Code = code;
    }
    
    public string Name { get; init; }
    public string Code { get; init;}

    public static GamePlatformEntity Create(string name, string code)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException(GamePlatformErrors.InvalidName);
        
        if (string.IsNullOrWhiteSpace(code))
            throw new DomainException(GamePlatformErrors.InvalidCode);
        
        return new GamePlatformEntity(
            name.Trim(),
            code.Trim().ToLowerInvariant());
    }
}