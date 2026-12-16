using Core.Abstractions.Errors;

namespace Core.Domain.Account;

public static class AccountErrors
{
    // Account
    public static Error IdentityAlreadyExists =>
            new (AccountCodes.IdentityAlreadyExists, ErrorType.Conflict, "The identity already exists");

    public static Error GamePlatformAccountAlreadyExists =>
            new (AccountCodes.GamePlatformAccountAlreadyExists, ErrorType.Conflict, "The game platform account already exists");

    public static Error InvalidStatusTransition =>
        new (AccountCodes.InvalidStatusTransition, ErrorType.Conflict, "The account status transition is not allowed");

    public static Error InvalidNickname =>
        new (AccountCodes.InvalidNickname, ErrorType.Validation, "The nickname is invalid");
    public static Error InvalidIdentityProvider =>
        new (AccountCodes.InvalidIdentityProvider, ErrorType.Validation, "The identity provider is invalid");

    public static Error NotFound =>
        new (AccountCodes.NotFound, ErrorType.NotFound, "The account was not found");

    public static Error NotActive =>
        new (AccountCodes.NotActive, ErrorType.Conflict, "The account is not active");
    public static Error Deactivated =>
        new (AccountCodes.Deactivated, ErrorType.Conflict, "The account is deactivated");
    public static Error Suspended =>
        new (AccountCodes.Suspended, ErrorType.Conflict, "The account is suspended");
    
    public static Error Banned =>
        new (AccountCodes.Banned, ErrorType.Conflict, "The account is banned");
    
    // Identity
    public static Error InvalidIdentityId =>
        new (AccountCodes.InvalidIdentityId, ErrorType.Validation, "The identity ID is invalid");
    
    public static Error InvalidAccountId =>
            new (AccountCodes.InvalidAccountId, ErrorType.Validation, "The account ID is invalid");
    
    // Game platform account
    public static Error InvalidGamePlatformId =>
        new(AccountCodes.InvalidGamePlatformId, ErrorType.Validation, "The game platform ID is invalid");

    public static Error InvalidGamePlatformAccountId =>
        new(AccountCodes.InvalidGamePlatformAccountId, ErrorType.Validation, "The game platform account ID is invalid");
    
    
    
    public static Error GamePlatformAccountNotFound =>
        new(AccountCodes.GamePlatformAccountNotFound, ErrorType.NotFound, "The game platform account was not found");
    
    public static Error GamePlatformAccountNotOwned =>
        new(AccountCodes.GamePlatformAccountNotOwned, ErrorType.Conflict, "The game platform account does not belong to this account");
}
