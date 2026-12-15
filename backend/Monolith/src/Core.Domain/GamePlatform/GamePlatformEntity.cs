using Core.Domain.Abstractions;

namespace Core.Domain.GamePlatform;

public sealed class GamePlatformEntity : AggregateRootBase<Guid>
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