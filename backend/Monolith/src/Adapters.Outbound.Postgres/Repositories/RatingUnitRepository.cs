using Adapters.Outbound.Postgres.DbContext;
using Core.Application.Ports.Persistence.Repositories;
using Core.Domain.RatingUnit;

namespace Adapters.Outbound.Postgres.Repositories;

public sealed class RatingUnitRepository : IRatingUnitRepository
{
    private readonly AppDbContext _dbContext;
    public RatingUnitRepository(AppDbContext dbContext)
        => _dbContext = dbContext;
    
    public async Task AddAsync(RatingUnitEntity ratingUnit, CancellationToken cancellationToken)
        => await _dbContext.RatingUnits.AddAsync(ratingUnit, cancellationToken);
}