using Core.Abstractions.Primitives;

namespace Core.Domain.Account;

public sealed class AccountCodes
{
    public static readonly ErrorCode InvalidIdentityId = new ("account.invalid-identity-id");
    public static readonly ErrorCode InvalidNickname = new ("account.invalid-nickname");
    public static readonly ErrorCode InvalidAccountId = new ("account.invalid-account-id");
    public static readonly ErrorCode IdentityAlreadyExist = new ("account.identity-already-exist");
    public static readonly ErrorCode GamePlatformAccountAlreadyExist = new ("account.game-platform-account-already-exist");
    public static readonly ErrorCode InvalidStatusTransition = new ("account.invalid-status-transition");
    public static readonly ErrorCode InvalidIdentityProvider = new ("account.invalid-identity-provider");
    public static readonly ErrorCode NotFound = new ("account.not-found");
    public static readonly ErrorCode NotActive = new ("account.not-active");
    public static readonly ErrorCode Deactivated = new ("account.deactivated");
    public static readonly ErrorCode Suspended = new ("account.suspended");
    public static readonly ErrorCode Banned = new ("account.banned");
    
    public static readonly ErrorCode InvalidPlatformId = new("game-platform-account.invalid-platform-id");
    public static readonly ErrorCode InvalidPlatformAccountId = new("game-platform-account.invalid-platform-account-id");
    public static readonly ErrorCode AlreadyExists = new("game-platform-account.already-exists");
    public static readonly ErrorCode GamePlatformAccountNotFound = new("game-platform-account.not-found");
    public static readonly ErrorCode NotOwned = new("game-platform-account.not-owned"); 
}
