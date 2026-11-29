using Adapters.Outbound.Postgres.DbContext;
using Core.Features.BoostRequest.GetById;
using Microsoft.EntityFrameworkCore;

namespace Adapters.Outbound.Postgres.Queries.EfCore.BoostRequest;

public sealed class GetByIdQueries : IGetByIdQueries
{
    private readonly AppDbContext _dbContext;
    
    public GetByIdQueries(AppDbContext dbContext)
        => _dbContext = dbContext;
    
    public Task<Projection?> GetBoostRequestByIdAsync(
        Guid boostRequestId,
        CancellationToken cancellationToken)
        => (from boostRequest in _dbContext.BoostRequests.AsNoTracking()
                join game in _dbContext.Games
                    on boostRequest.GameId equals game.Id
                join unit in _dbContext.RatingUnits
                    on boostRequest.RatingRange.Start.UnitId equals unit.Id
                where boostRequest.Id == boostRequestId
                select new Projection(
                    boostRequest.Id,
                    boostRequest.CustomerId,
                    boostRequest.GameId,
                    game.Name,
                    boostRequest.Price.Amount,
                    boostRequest.RatingRange.Start.Value,
                    boostRequest.RatingRange.End.Value,
                    unit.Name,
                    boostRequest.Description,
                    boostRequest.MaxCompletionDuration.Value,
                    boostRequest.RequestedAt,
                    boostRequest.Status))
            .FirstOrDefaultAsync(x => x.Id == boostRequestId, cancellationToken);
}