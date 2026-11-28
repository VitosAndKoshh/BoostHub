using Adapters.Outbound.Postgres.DbContext;
using Adapters.Outbound.Postgres.Queries.EfCore.Extensions;
using Core.Application.Pagination;
using Core.Features.BoostRequest.Get;
using Microsoft.EntityFrameworkCore;

namespace Adapters.Outbound.Postgres.Queries.EfCore.BoostRequest;

public sealed class GetQueries : IGetQueries
{
    private readonly AppDbContext _dbContext;

    public GetQueries(AppDbContext dbContext)
        => _dbContext = dbContext;
    
    public async Task<PagedResult<Projection>> GetBoostRequestsAsync(
        PaginationOptions pagination,
        CancellationToken cancellationToken)
        => await (
                from boostRequest in _dbContext.BoostRequests.AsNoTracking()
                orderby boostRequest.RequestedAt, boostRequest.Id
                select new Projection(
                    boostRequest.Id,
                    boostRequest.CustomerId,
                    boostRequest.GameId,
                    boostRequest.Price.Amount,
                    boostRequest.RatingRange.Start.Value,
                    boostRequest.RatingRange.End.Value,
                    boostRequest.RatingRange.Start.UnitId,
                    boostRequest.Description,
                    boostRequest.MaxCompletionDuration.Value,
                    boostRequest.RequestedAt,
                    boostRequest.Status))
            .ToPaginatedResultAsync(pagination, cancellationToken);
}