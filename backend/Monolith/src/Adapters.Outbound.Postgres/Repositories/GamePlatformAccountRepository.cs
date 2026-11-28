using Adapters.Outbound.Postgres.DbContext;
using Core.Application.Ports.Persistence.Repositories;
using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Adapters.Outbound.Postgres.Repositories;

public sealed class GamePlatformAccountRepository : IGamePlatformAccountRepository
{
    private readonly AppDbContext _dbContext;
    
    public GamePlatformAccountRepository(AppDbContext dbContext)
        => _dbContext = dbContext;
    
    public async Task<GamePlatformAccountEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => await _dbContext.GamePlatformAccounts
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<bool> ExistsAsync(Guid accountId, Guid platformId, string platformAccountId,
        CancellationToken cancellationToken)
        => await _dbContext.GamePlatformAccounts
            .AnyAsync(x => x.AccountId == accountId &&
                           x.GamePlatformId == platformId &&
                           x.PlatformAccountId == platformAccountId,
                cancellationToken);

    public async Task AddAsync(GamePlatformAccountEntity gamePlatformAccount, CancellationToken cancellationToken)
        => await _dbContext.GamePlatformAccounts.AddAsync(gamePlatformAccount, cancellationToken);
}