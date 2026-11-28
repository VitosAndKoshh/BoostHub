namespace Core.Features.GamePlatformAccount.Create;

public sealed record Request(Guid GamePlatformId, string PlatformAccountId);