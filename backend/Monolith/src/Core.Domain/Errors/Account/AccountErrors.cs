using Core.Abstractions.Errors;

namespace Core.Domain.Errors.Account;

public static class AccountErrors
{
    public static Error InvalidIdentityId =>
        new (AccountCodes.InvalidIdentityId, ErrorType.Validation, "Invalid identity id");
    
    public static Error InvalidAccountId =>
            new (AccountCodes.InvalidAccountId, ErrorType.Validation, "Invalid account id");

    public static Error IdentityAlreadyExist =>
            new (AccountCodes.IdentityAlreadyExist, ErrorType.Conflict, "Identity already exist");

    public static Error GamePlatformAccountAlreadyExist =>
            new (AccountCodes.GamePlatformAccountAlreadyExist, ErrorType.Conflict, "Game platform account already exist");

    public static Error InvalidStatusTransition =>
        new (AccountCodes.InvalidStatusTransition, ErrorType.Conflict, "Invalid account status transition");

    public static Error InvalidNickname =>
        new (AccountCodes.InvalidNickname, ErrorType.Validation, "Invalid nickname");
    
    public static Error InvalidIdentityProvider =>
        new (AccountCodes.InvalidIdentityProvider, ErrorType.Validation, "Invalid identity provider");

    public static Error NotFound =>
        new (AccountCodes.NotFound, ErrorType.NotFound, "Account not found");

    public static Error NotActive =>
        new (AccountCodes.NotActive, ErrorType.Conflict, "Account is not active");
    
    public static Error Deactivated =>
        new (AccountCodes.Deactivated, ErrorType.Conflict, "Account is deactivated");
    
    public static Error Suspended =>
        new (AccountCodes.Suspended, ErrorType.Conflict, "Account is suspended");
    
    public static Error Banned =>
        new (AccountCodes.Banned, ErrorType.Conflict, "Account is banned");
}
