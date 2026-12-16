using Core.Abstractions.Primitives;

namespace Core.Domain.Booster;

public sealed class BoosterCodes
{
    // Booster
    public static readonly ErrorCode InvalidAccountId = new ("booster.invalid-account-id");
    public static readonly ErrorCode InvalidStatus = new ("booster.invalid-status");
    public static readonly ErrorCode InvalidStatusTransition = new ("booster.invalid-status-transition");
    public static readonly ErrorCode InvalidDiscordNickname = new ("booster.invalid-discord-nickname");
    public static readonly ErrorCode AlreadyExists = new ("booster.already-exists");
    public static readonly ErrorCode HaveNotApprovedBoostApplication = new ("booster.have-not-approved-boost-application");
    public static readonly ErrorCode NotFound = new ("booster.not-found");
    public static readonly ErrorCode NotActive = new ("booster.not-active");
    public static readonly ErrorCode Deactivated = new ("booster.deactivated");
    public static readonly ErrorCode Suspended = new ("booster.suspended");
    public static readonly ErrorCode Banned = new ("booster.banned");
    
    // Booster application
    public static readonly ErrorCode InvalidBoosterId = new("booster.application.invalid-booster-id");
    public static readonly ErrorCode InvalidReviewerUserId = new("booster.application.invalid-reviewer-user-id");
    public static readonly ErrorCode InvalidRejectionReason = new("booster.application.invalid-rejection-reason");
    public static readonly ErrorCode LimitReached = new("booster.application.limit-reached");
    public static readonly ErrorCode AlreadyReviewed = new("booster.application.already-reviewed");
    public static readonly ErrorCode ApplicationAlreadyExists = new("booster.application.already-exists");
    public static readonly ErrorCode ApplicationNotFound = new("booster.application.not-found");
    public static readonly ErrorCode InvalidId = new("booster.application.invalid-id");
}
