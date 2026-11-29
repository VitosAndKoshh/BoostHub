using Adapters.Outbound.Postgres.DbContext;
using Adapters.Outbound.Postgres.Queries.EfCore.Extensions;
using Core.Application.Pagination;
using Core.Features.Offer.GetMy;
using Microsoft.EntityFrameworkCore;

namespace Adapters.Outbound.Postgres.Queries.EfCore.Offer;

public sealed class GetMyQueries : IGetMyQueries
{
    private readonly AppDbContext _dbContext;
    public GetMyQueries(AppDbContext dbContext)
        => _dbContext = dbContext;

    public async Task<PagedResult<Projection>> GetMyAsync(Guid boosterId, PaginationOptions pagination, CancellationToken cancellationToken)
        => await (
                from offer in _dbContext.Offers.AsNoTracking()
                where offer.BoosterId == boosterId
                orderby offer.CreatedAt descending, offer.Id ascending
                select new Projection(
                    offer.Id,
                    offer.BoostRequestId,
                    offer.Price.Amount,
                    offer.Description,
                    (int)offer.MaxCompletionDuration.Value.TotalMinutes,
                    offer.Status,
                    offer.CreatedAt))
            .OrderByDescending(x => x.CreatedAt)
            .ThenBy(x => x.Id)
            .ToPaginatedResultAsync(pagination, cancellationToken);
}
