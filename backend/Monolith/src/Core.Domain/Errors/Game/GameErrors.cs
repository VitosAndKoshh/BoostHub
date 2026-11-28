using Core.Abstractions.Errors;

namespace Core.Domain.Errors.Game;

public static class GameErrors
{
    public static Error InvalidCode =>
        new (GameCodes.InvalidCode, ErrorType.Validation, "Invalid game code");

    public static Error InvalidName =>
        new (GameCodes.InvalidName, ErrorType.Validation, "Invalid game name");
    
    public static Error InvalidUnit =>
        new (GameCodes.InvalidUnit, ErrorType.Validation, "Invalid game unit");

    public static Error AlreadyExists =>
        new (GameCodes.AlreadyExists, ErrorType.Conflict, "Game already exists");
    
    public static Error NotFound =>
        new (GameCodes.NotFound, ErrorType.NotFound, "Game not found");
}
