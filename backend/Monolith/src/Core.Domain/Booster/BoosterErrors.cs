using Core.Abstractions.Errors;

namespace Core.Domain.Booster;

public static class BoosterErrors
{
    public static Error InvalidAccountId =>
        new (BoosterCodes.InvalidAccountId, ErrorType.Validation, "Invalid account id");
    
    public static Error InvalidStatus =>
        new (BoosterCodes.InvalidStatus, ErrorType.Validation, "Invalid status");

    public static Error InvalidStatusTransition =>
        new (BoosterCodes.InvalidStatusTransition, ErrorType.Conflict, "Invalid booster status transition");
    
    public static Error InvalidDiscordNickname =>
        new (BoosterCodes.InvalidDiscordNickname, ErrorType.Validation, "Invalid discord nickname");

    public static Error AlreadyExists =>
        new (BoosterCodes.AlreadyExists, ErrorType.Conflict, "Booster already exists for account");

    public static Error HaventApprovedBoostApplication =>
        new(BoosterCodes.HaveNotApprovedBoostApplication, ErrorType.Conflict,
            "Booster hasn't approved boost application");
    
    public static Error NotFound =>
        new (BoosterCodes.NotFound, ErrorType.NotFound, "Booster not found");
    
    public static Error NotActive =>
        new (BoosterCodes.NotActive, ErrorType.Conflict, "Booster is not active");
    
    public static Error Deactivated =>
        new (BoosterCodes.Deactivated, ErrorType.Conflict, "Booster is deactivated");
    
    public static Error Suspended =>
        new (BoosterCodes.Suspended, ErrorType.Conflict, "Booster is suspended");
    
    public static Error Banned =>
        new (BoosterCodes.Banned, ErrorType.Conflict, "Booster is banned");
    
    public static Error InvalidBoosterId =>
        new(BoosterCodes.InvalidBoosterId, ErrorType.Validation, "Invalid booster id");

    public static Error InvalidReviewerUserId =>
        new(BoosterCodes.InvalidReviewerUserId, ErrorType.Validation, "Invalid reviewer user id");

    public static Error InvalidRejectionReason =>
        new(BoosterCodes.InvalidRejectionReason, ErrorType.Validation, "Invalid rejection reason");
    
    public static Error LimitReached =>
        new(BoosterCodes.LimitReached, ErrorType.Conflict, "Booster application rejected limit reached");

    public static Error AlreadyReviewed =>
        new(BoosterCodes.AlreadyReviewed, ErrorType.Conflict, "Booster application has already been reviewed");
    
    public static Error ApplicationAlreadyExists =>
        new(BoosterCodes.AlreadyExists, ErrorType.Conflict, "Booster application already exists");
    
    public static Error ApplicationNotFound =>
        new(BoosterCodes.NotFound, ErrorType.NotFound, "Booster application not found");
}
