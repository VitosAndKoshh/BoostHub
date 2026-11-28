using Core.Abstractions.Errors;

namespace Core.Domain.Errors.GamePlatform;

public static class GamePlatformErrors
{
    public static Error InvalidCode =>
        new (GamePlatformCodes.InvalidCode, ErrorType.Validation, "Invalid game platform code");

    public static Error InvalidName =>
        new (GamePlatformCodes.InvalidName, ErrorType.Validation, "Invalid game platform name");

    public static Error AlreadyExists =>
        new (GamePlatformCodes.AlreadyExists, ErrorType.Conflict, "Game platform already exists");
    
    public static Error NotFound =>
        new (GamePlatformCodes.NotFound, ErrorType.NotFound, "Game platform not found");
}