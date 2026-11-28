using Core.Abstractions.Errors;

namespace Core.Domain.Errors.GameAccount;

public static class GameAccountErrors
{
    public static Error InvalidPlatformAccountId =>
        new (GameAccountCodes.InvalidPlatformAccountId, ErrorType.Validation, "Invalid platform account id");
    
    public static Error InvalidGameId =>
        new (GameAccountCodes.InvalidGameId, ErrorType.Validation, "Invalid game id");

    public static Error InvalidRating =>
        new(GameAccountCodes.InvalidRating, ErrorType.Validation, "Invalid rating");
    
    public static Error AlreadyExists =>
        new (GameAccountCodes.AlreadyExists, ErrorType.Conflict, "Game account already exists");
}