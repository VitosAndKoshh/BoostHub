using Core.Abstractions.Primitives;

namespace Core.Domain.Account;

public sealed class AccountCodes
{
    // Account
    public static readonly ErrorCode InvalidNickname = new ("account.invalid-nickname");
    public static readonly ErrorCode InvalidStatusTransition = new ("account.invalid-status-transition");
    public static readonly ErrorCode NotFound = new ("account.not-found");
    public static readonly ErrorCode NotActive = new ("account.not-active");
    public static readonly ErrorCode Deactivated = new ("account.deactivated");
    public static readonly ErrorCode Suspended = new ("account.suspended");
    public static readonly ErrorCode Banned = new ("account.banned");
    // Identity
    public static readonly ErrorCode IdentityAlreadyExists = new ("account.identity.already-exists");
    public static readonly ErrorCode InvalidIdentityProvider = new ("account.identity.invalid-provider");
    public static readonly ErrorCode InvalidAccountId = new ("account.identity.invalid-account-id");
    public static readonly ErrorCode InvalidIdentityId = new ("account.identity.invalid-identity-id");
    
    // Game platform account
    public static readonly ErrorCode GamePlatformAccountAlreadyExists = new ("account.game-platform-account.already-exists");
    public static readonly ErrorCode InvalidGamePlatformId = new("account.game-platform-account.invalid-game-platform-id");
    public static readonly ErrorCode InvalidGamePlatformAccountId = new("account.game-platform-account.invalid-game-platform-account-id");
    public static readonly ErrorCode GamePlatformAccountNotFound = new("account.game-platform-account.not-found");
    public static readonly ErrorCode GamePlatformAccountNotOwned = new("account.game-platform-account.not-owned");
}
