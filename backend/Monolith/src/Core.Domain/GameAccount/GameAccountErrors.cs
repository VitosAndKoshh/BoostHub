using Core.Abstractions.Errors;

namespace Core.Domain.GameAccount;

public static class GameAccountErrors
{
    public static Error InvalidPlatformAccountId =>
        new (GameAccountCodes.InvalidPlatformAccountId, ErrorType.Validation, "The platform account ID is invalid");
    
    public static Error InvalidGameId =>
        new (GameAccountCodes.InvalidGameId, ErrorType.Validation, "The game ID is invalid");

    public static Error InvalidRating =>
        new(GameAccountCodes.InvalidRating, ErrorType.Validation, "The rating is invalid");
    
    public static Error AlreadyExists =>
        new (GameAccountCodes.AlreadyExists, ErrorType.Conflict, "The game account already exists");
}
