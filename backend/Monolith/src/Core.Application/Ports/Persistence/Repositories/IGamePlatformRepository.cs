using Core.Domain.GamePlatform;

namespace Core.Application.Ports.Persistence.Repositories;

public interface IGamePlatformRepository
{
    Task AddAsync(GamePlatformEntity gamePlatformAccount, CancellationToken cancellationToken);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken);
    Task<bool> ExistsAsync(string code, CancellationToken cancellationToken);
}