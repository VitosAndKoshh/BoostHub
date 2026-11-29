using Adapters.Outbound.Postgres.DbContext;
using Adapters.Outbound.Postgres.Queries.EfCore.Extensions;
using Core.Application.Pagination;
using Core.Features.GamePlatform.Get;
using Microsoft.EntityFrameworkCore;

namespace Adapters.Outbound.Postgres.Queries.EfCore.GamePlatform;

public sealed class GetQueries : IGamePlatformQueries
{
    private readonly AppDbContext _dbContext;
    
    public GetQueries(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    public async Task<PagedResult<Projection>> GetGamePlatformsAsync(
        PaginationOptions pagination, CancellationToken cancellationToken)
        => await (
                from gamePlatform in _dbContext.GamePlatforms.AsNoTracking()
                orderby gamePlatform.Name, gamePlatform.Id
                select new Projection(gamePlatform.Id, gamePlatform.Name, gamePlatform.Code)
            ).ToPaginatedResultAsync(pagination, cancellationToken);
}
