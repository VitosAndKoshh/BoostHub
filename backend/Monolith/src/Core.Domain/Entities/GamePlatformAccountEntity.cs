using Core.Domain.Errors.GamePlatformAccount;
using Core.Domain.Exceptions;

namespace Core.Domain.Entities;

public sealed class GamePlatformAccountEntity : EntityBase<Guid>
{
    // For EF Core
    private GamePlatformAccountEntity()
    {
        PlatformAccountId = null!;
    }

    private GamePlatformAccountEntity(
        Guid accountId,
        Guid gamePlatformId,
        string platformAccountId)
    {
        AccountId = accountId;
        GamePlatformId = gamePlatformId;
        PlatformAccountId = platformAccountId;
    }

    public Guid AccountId { get; init; }
    public Guid GamePlatformId { get; init; }
    public string PlatformAccountId { get; init; }

    public static GamePlatformAccountEntity Create(
        Guid accountId,
        Guid gamePlatformId,
        string platformAccountId)
    {
        if (accountId == Guid.Empty)
            throw new DomainException(GamePlatformAccountErrors.InvalidAccountId);

        if (gamePlatformId == Guid.Empty)
            throw new DomainException(GamePlatformAccountErrors.InvalidPlatformId);

        if (string.IsNullOrWhiteSpace(platformAccountId))
            throw new DomainException(GamePlatformAccountErrors.InvalidPlatformAccountId);

        return new GamePlatformAccountEntity(accountId, gamePlatformId, platformAccountId.Trim());
    }
}
