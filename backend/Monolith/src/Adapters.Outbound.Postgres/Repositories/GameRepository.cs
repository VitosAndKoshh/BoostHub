using Adapters.Outbound.Postgres.DbContext;
using Core.Application.Ports.Persistence.Repositories;
using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Adapters.Outbound.Postgres.Repositories;

public sealed class GameRepository : IGameRepository
{
    private readonly AppDbContext _dbContext;
    
    public GameRepository(AppDbContext dbContext)
        => _dbContext = dbContext;
    
    public async Task<GameEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => await _dbContext.Games.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task AddAsync(GameEntity game, CancellationToken cancellationToken)
        => await _dbContext.Games.AddAsync(game, cancellationToken);

    public async Task<bool> ExistsAsync(string code, CancellationToken cancellationToken)
        => await _dbContext.Games.AnyAsync(x => x.Code == code, cancellationToken);
}