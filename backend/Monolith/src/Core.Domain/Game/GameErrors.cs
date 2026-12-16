using Core.Abstractions.Errors;

namespace Core.Domain.Game;

public static class GameErrors
{
    public static Error InvalidCode =>
        new (GameCodes.InvalidCode, ErrorType.Validation, "The game code is invalid");

    public static Error InvalidName =>
        new (GameCodes.InvalidName, ErrorType.Validation, "The game name is invalid");
    
    public static Error InvalidUnit =>
        new (GameCodes.InvalidUnit, ErrorType.Validation, "The game unit is invalid");

    public static Error AlreadyExists =>
        new (GameCodes.AlreadyExists, ErrorType.Conflict, "The game already exists");
    
    public static Error NotFound =>
        new (GameCodes.NotFound, ErrorType.NotFound, "The game was not found");
}
