using Core.Abstractions.Errors;

namespace Core.Domain.Errors.GamePlatformAccount;

public static class GamePlatformAccountErrors
{
    public static Error InvalidAccountId =>
        new(GamePlatformAccountCodes.InvalidAccountId, ErrorType.Validation, "Invalid account id");

    public static Error InvalidPlatformId =>
        new(GamePlatformAccountCodes.InvalidPlatformId, ErrorType.Validation, "Invalid game platform Id");

    public static Error InvalidPlatformAccountId =>
        new(GamePlatformAccountCodes.InvalidPlatformAccountId, ErrorType.Validation, "Invalid platform user id");
    
    public static Error AlreadyExists =>
        new(GamePlatformAccountCodes.AlreadyExists, ErrorType.Conflict, "Game platform account already exists");
    
    public static Error NotFound =>
        new(GamePlatformAccountCodes.NotFound, ErrorType.NotFound, "Game platform account not found");
    
    public static Error NotOwned =>
        new(GamePlatformAccountCodes.NotOwned, ErrorType.Conflict, "Game platform account is not owned");
}
