namespace Core.Features.GamePlatformAccount.Create;

public sealed record Command(Guid GamePlatformId, string PlatformAccountId);