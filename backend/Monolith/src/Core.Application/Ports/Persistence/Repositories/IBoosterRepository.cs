using Core.Domain.Entities;

namespace Core.Application.Ports.Persistence.Repositories;

public interface IBoosterRepository
{
    Task<BoosterEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<BoosterEntity?> GetByAccountIdAsync(Guid accountId, CancellationToken cancellationToken);
    Task<bool> ExistsByAccountIdAsync(Guid accountId, CancellationToken cancellationToken);
    Task AddAsync(BoosterEntity booster, CancellationToken cancellationToken);
}
