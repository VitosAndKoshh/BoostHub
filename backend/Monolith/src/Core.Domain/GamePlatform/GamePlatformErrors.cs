using Core.Abstractions.Errors;

namespace Core.Domain.GamePlatform;

public static class GamePlatformErrors
{
    public static Error InvalidCode =>
        new (GamePlatformCodes.InvalidCode, ErrorType.Validation, "The game platform code is invalid");

    public static Error InvalidName =>
        new (GamePlatformCodes.InvalidName, ErrorType.Validation, "The game platform name is invalid");

    public static Error AlreadyExists =>
        new (GamePlatformCodes.AlreadyExists, ErrorType.Conflict, "The game platform already exists");
    
    public static Error NotFound =>
        new (GamePlatformCodes.NotFound, ErrorType.NotFound, "The game platform was not found");
}
