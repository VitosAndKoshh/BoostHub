using Core.Domain.GameAccount;

namespace Core.Application.Ports.Persistence.Repositories;

public interface IGameAccountRepository
{
    Task AddAsync(GameAccountEntity gameAccount, CancellationToken cancellationToken);
    Task<bool> ExistsAsync(Guid platformAccountId, Guid gameId, CancellationToken cancellationToken);
}