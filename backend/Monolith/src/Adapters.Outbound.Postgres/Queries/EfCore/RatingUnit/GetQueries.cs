using Adapters.Outbound.Postgres.DbContext;
using Adapters.Outbound.Postgres.Queries.EfCore.Extensions;
using Core.Application.Pagination;
using Core.Features.RatingUnit.Get;
using Microsoft.EntityFrameworkCore;

namespace Adapters.Outbound.Postgres.Queries.EfCore.RatingUnit;

public sealed class GetQueries : IGetRatingUnitQueries
{
    private readonly AppDbContext _dbContext;
    public GetQueries(AppDbContext dbContext)
        => _dbContext = dbContext;
    
    public async Task<PagedResult<Projection>> GetRatingUnitsAsync(
        PaginationOptions pagination, CancellationToken cancellationToken)
        => await (
            from ratingUnit in _dbContext.RatingUnits.AsNoTracking()
            orderby ratingUnit.Name, ratingUnit.Id
            select new Projection(
                ratingUnit.Id,
                ratingUnit.Name))
        .ToPaginatedResultAsync(pagination, cancellationToken);
}
