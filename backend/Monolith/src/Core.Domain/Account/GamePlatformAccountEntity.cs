using Core.Domain.Abstractions;

namespace Core.Domain.Account;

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
            throw new DomainException(AccountErrors.InvalidAccountId);

        if (gamePlatformId == Guid.Empty)
            throw new DomainException(AccountErrors.InvalidGamePlatformId);

        if (string.IsNullOrWhiteSpace(platformAccountId))
            throw new DomainException(AccountErrors.InvalidGamePlatformAccountId);

        return new GamePlatformAccountEntity(accountId, gamePlatformId, platformAccountId.Trim());
    }
}
