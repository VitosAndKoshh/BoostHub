using Adapters.Outbound.Postgres.DbContext;
using Core.Application.Ports.Persistence.Repositories;
using Core.Domain.GamePlatform;
using Microsoft.EntityFrameworkCore;

namespace Adapters.Outbound.Postgres.Repositories;

public sealed class GamePlatformRepository : IGamePlatformRepository
{
    private readonly AppDbContext _dbContext;

    public GamePlatformRepository(AppDbContext dbContext)
        => _dbContext = dbContext;
    
    public async Task AddAsync(GamePlatformEntity gamePlatformAccount, CancellationToken cancellationToken)
        => await _dbContext.GamePlatforms.AddAsync(gamePlatformAccount, cancellationToken);

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken)
        => await _dbContext.GamePlatforms
            .AnyAsync(x => x.Id == id, cancellationToken);

    public async Task<bool> ExistsAsync(string code, CancellationToken cancellationToken)
        => await _dbContext.GamePlatforms
            .AnyAsync(x => x.Code == code, cancellationToken);
}