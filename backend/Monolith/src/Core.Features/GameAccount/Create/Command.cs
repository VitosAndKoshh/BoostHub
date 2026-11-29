namespace Core.Features.GameAccount.Create;

public sealed record Command(Guid PlatformAccountId, Guid GameId, int Rating);