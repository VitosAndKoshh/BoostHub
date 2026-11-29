using Core.Abstractions.Primitives;

namespace Core.Domain.Errors.Booster;

public sealed class BoosterCodes
{
    public static readonly ErrorCode InvalidAccountId = new ("booster.invalid-account-id");
    public static readonly ErrorCode InvalidStatus = new ("booster.invalid-status");
    public static readonly ErrorCode InvalidStatusTransition = new ("booster.invalid-status-transition");
    public static readonly ErrorCode InvalidDiscordNickname = new ("booster.invalid-discord-nickname");
    public static readonly ErrorCode AlreadyExists = new ("booster.already-exists");
    public static readonly ErrorCode HaventApprovedBoostApplication = new ("booster.havent-approved-boost-application");
    public static readonly ErrorCode NotFound = new ("booster.not-found");
    public static readonly ErrorCode NotActive = new ("booster.not-active");
    public static readonly ErrorCode Deactivated = new ("booster.deactivated");
    public static readonly ErrorCode Suspended = new ("booster.suspended");
    public static readonly ErrorCode Banned = new ("booster.banned");
}
