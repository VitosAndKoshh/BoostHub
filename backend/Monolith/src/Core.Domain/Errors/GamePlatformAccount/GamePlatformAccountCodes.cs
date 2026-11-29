using Core.Abstractions.Primitives;

namespace Core.Domain.Errors.GamePlatformAccount;

public static class GamePlatformAccountCodes
{
    public static readonly ErrorCode InvalidAccountId = new("game-platform-account.invalid-account-id");
    public static readonly ErrorCode InvalidPlatformId = new("game-platform-account.invalid-platform-id");
    public static readonly ErrorCode InvalidPlatformAccountId = new("game-platform-account.invalid-platform-account-id");
    public static readonly ErrorCode AlreadyExists = new("game-platform-account.already-exists");
    public static readonly ErrorCode NotFound = new("game-platform-account.not-found");
    public static readonly ErrorCode NotOwned = new("game-platform-account.not-owned");   
}
