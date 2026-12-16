using Core.Abstractions.Errors;

namespace Core.Domain.Booster;

public static class BoosterErrors
{
    // Booster
    public static Error InvalidAccountId =>
        new (BoosterCodes.InvalidAccountId, ErrorType.Validation, "The account ID is invalid");
    
    public static Error InvalidStatus =>
        new (BoosterCodes.InvalidStatus, ErrorType.Validation, "The booster status is invalid");

    public static Error InvalidStatusTransition =>
        new (BoosterCodes.InvalidStatusTransition, ErrorType.Conflict, "The booster status transition is not allowed");
    
    public static Error InvalidDiscordNickname =>
        new (BoosterCodes.InvalidDiscordNickname, ErrorType.Validation, "The Discord nickname is invalid");

    public static Error AlreadyExists =>
        new (BoosterCodes.AlreadyExists, ErrorType.Conflict, "The booster already exists for the account");

    public static Error HaveNotApprovedBoostApplication =>
        new(BoosterCodes.HaveNotApprovedBoostApplication, ErrorType.Conflict,
            "The booster has not approved the boost application");
    
    public static Error NotFound =>
        new (BoosterCodes.NotFound, ErrorType.NotFound, "The booster was not found");
    
    public static Error NotActive =>
        new (BoosterCodes.NotActive, ErrorType.Conflict, "The booster is not active");
    
    public static Error Deactivated =>
        new (BoosterCodes.Deactivated, ErrorType.Conflict, "The booster is deactivated");
    
    public static Error Suspended =>
        new (BoosterCodes.Suspended, ErrorType.Conflict, "The booster is suspended");
    
    public static Error Banned =>
        new (BoosterCodes.Banned, ErrorType.Conflict, "The booster is banned");
    
    // Booster application
    public static Error InvalidBoosterId =>
        new(BoosterCodes.InvalidBoosterId, ErrorType.Validation, "The booster ID is invalid");

    public static Error InvalidReviewerUserId =>
        new(BoosterCodes.InvalidReviewerUserId, ErrorType.Validation, "The reviewer user ID is invalid");

    public static Error InvalidRejectionReason =>
        new(BoosterCodes.InvalidRejectionReason, ErrorType.Validation, "The rejection reason is invalid");
    
    public static Error LimitReached =>
        new(BoosterCodes.LimitReached, ErrorType.Conflict, "The booster application limit has been reached");

    public static Error AlreadyReviewed =>
        new(BoosterCodes.AlreadyReviewed, ErrorType.Conflict, "The booster application has already been reviewed");
    
    public static Error ApplicationAlreadyExists =>
        new(BoosterCodes.ApplicationAlreadyExists, ErrorType.Conflict, "The booster application already exists");
    
    public static Error ApplicationNotFound =>
        new(BoosterCodes.ApplicationNotFound, ErrorType.NotFound, "The booster application was not found");
}
