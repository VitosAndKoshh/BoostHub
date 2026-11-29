using Core.Abstractions.Errors;

namespace Core.Domain.Errors.Booster;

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
        new(BoosterCodes.HaventApprovedBoostApplication, ErrorType.Conflict,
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
}
