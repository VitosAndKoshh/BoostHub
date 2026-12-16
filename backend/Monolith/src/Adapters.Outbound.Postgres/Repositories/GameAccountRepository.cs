using Adapters.Outbound.Postgres.DbContext;
using Core.Application.Ports.Persistence.Repositories;
using Core.Domain.GameAccount;
using Microsoft.EntityFrameworkCore;

namespace Adapters.Outbound.Postgres.Repositories;

public sealed class GameAccountRepository : IGameAccountRepository
{
    private readonly AppDbContext _dbContext;
    public GameAccountRepository(AppDbContext dbContext)
        => _dbContext = dbContext;

    public async Task AddAsync(GameAccountEntity gameAccount, CancellationToken cancellationToken)
        => await _dbContext.GameAccounts.AddAsync(gameAccount, cancellationToken);

    public async Task<bool> ExistsAsync(Guid platformAccountId, Guid gameId, CancellationToken cancellationToken)
        => await _dbContext.GameAccounts
            .AnyAsync(x => 
                    x.GamePlatformAccountId == platformAccountId &&
                    x.GameId == gameId,
                cancellationToken);
}