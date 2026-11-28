namespace Core.Features.GameAccount.Create;

public sealed record Request(Guid PlatformAccountId, Guid GameId, int Rating);