using Core.Abstractions.Primitives;

namespace Core.Domain.Errors.GameAccount;

public sealed class GameAccountCodes
{
    public static readonly ErrorCode InvalidPlatformAccountId = new("game-account.invalid-platform-account-id");
    public static readonly ErrorCode InvalidGameId = new("game-account.invalid-game-id");
    public static readonly ErrorCode InvalidRating = new("game-account.invalid-rating");
    public static readonly ErrorCode AlreadyExists = new("game-account.already-exists");   
}