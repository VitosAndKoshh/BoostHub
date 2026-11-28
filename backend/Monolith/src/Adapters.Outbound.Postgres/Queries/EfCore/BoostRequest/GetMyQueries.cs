using Adapters.Outbound.Postgres.DbContext;
using Adapters.Outbound.Postgres.Queries.EfCore.Extensions;
using Core.Application.Pagination;
using Core.Features.BoostRequest.GetMy;
using Microsoft.EntityFrameworkCore;

namespace Adapters.Outbound.Postgres.Queries.EfCore.BoostRequest;

public sealed class GetMyQueries : IGetMyQueries
{
    private readonly AppDbContext _dbContext;
    
    public GetMyQueries(AppDbContext dbContext)
        => _dbContext = dbContext;
    
    public async Task<PagedResult<Projection>> GetMyBoostRequestsAsync(
        Guid customerId,
        PaginationOptions pagination,
        CancellationToken cancellationToken)
        => await (
                from boostRequest in _dbContext.BoostRequests.AsNoTracking()
                join game in _dbContext.Games
                    on boostRequest.GameId equals game.Id
                join unit in _dbContext.RatingUnits
                    on boostRequest.RatingRange.Start.UnitId equals unit.Id
                where boostRequest.CustomerId == customerId
                orderby boostRequest.RequestedAt, boostRequest.Id
                select new Projection(
                    boostRequest.Id,
                    boostRequest.CustomerId,
                    game.Name,
                    boostRequest.Price.Amount,
                    boostRequest.RatingRange.Start.Value,
                    boostRequest.RatingRange.End.Value,
                    unit.Name,
                    boostRequest.Description,
                    boostRequest.MaxCompletionDuration.Value,
                    boostRequest.RequestedAt,
                    boostRequest.Status))
            .ToPaginatedResultAsync(pagination, cancellationToken);
}