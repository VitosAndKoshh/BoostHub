using Adapters.Outbound.Postgres.DbContext;
using Adapters.Outbound.Postgres.Queries.EfCore.Extensions;
using Core.Application.Pagination;
using Core.Features.Offer.GetByBoostRequest;
using Microsoft.EntityFrameworkCore;

namespace Adapters.Outbound.Postgres.Queries.EfCore.Offer;

public sealed class GetByBoostRequestQueries : IGetByBoostRequestQueries
{
    private readonly AppDbContext _dbContext;
    public GetByBoostRequestQueries(AppDbContext dbContext)
        => _dbContext = dbContext;

    public async Task<PagedResult<Projection>> GetByBoostRequestAsync(Guid boostRequestId, PaginationOptions pagination, CancellationToken cancellationToken)
        => await (
                    from offer in _dbContext.Offers.AsNoTracking()
                    where offer.BoostRequestId == boostRequestId
                    orderby offer.Id
                    select new Projection(
                        offer.Id,
                        offer.Price.Amount,
                        offer.Description,
                        (int)offer.MaxCompletionDuration.Value.TotalMinutes)
                )
            .ToPaginatedResultAsync(pagination, cancellationToken);
}