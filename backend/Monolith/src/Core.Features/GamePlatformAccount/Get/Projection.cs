namespace Core.Features.GamePlatformAccount.Get;

public sealed record Projection(
    Guid Id,
    Guid GamePlatformId,
    string PlatformName,
    string PlatformAccountId
);