using Core.Domain.Entities;

namespace Core.Application.Ports.Persistence.Repositories;

public interface IGameRepository
{
    Task<GameEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task AddAsync(GameEntity game, CancellationToken cancellationToken);
    Task<bool> ExistsAsync(string code, CancellationToken cancellationToken);
}