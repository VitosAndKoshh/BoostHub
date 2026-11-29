using Core.Abstractions.Primitives;

namespace Core.Domain.Errors.GamePlatform;

public sealed class GamePlatformCodes
{
    public static readonly ErrorCode InvalidCode = new ("game-platform.invalid-code");
    public static readonly ErrorCode InvalidName = new ("game-platform.invalid-name");
    public static readonly ErrorCode AlreadyExists = new ("game-platform.already-exists");
    public static readonly ErrorCode NotFound = new ("game-platform.not-found");
}