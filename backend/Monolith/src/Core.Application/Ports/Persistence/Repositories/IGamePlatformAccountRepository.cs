using Core.Domain.Entities;

namespace Core.Application.Ports.Persistence.Repositories;

public interface IGamePlatformAccountRepository
{
    Task<GamePlatformAccountEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<bool> ExistsAsync(Guid accountId, Guid platformId, string platformAccountId, CancellationToken cancellationToken);
    Task AddAsync(GamePlatformAccountEntity gamePlatformAccount, CancellationToken cancellationToken);
}