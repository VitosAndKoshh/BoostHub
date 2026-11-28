using Adapters.Outbound.Postgres.DbContext;
using Adapters.Outbound.Postgres.Queries.EfCore.Extensions;
using Core.Application.Pagination;
using Core.Features.GamePlatformAccount.Get;

namespace Adapters.Outbound.Postgres.Queries.EfCore.GamePlatformAccount;

public sealed class GetQueries : IGamePlatformAccountQueries
{
    private readonly AppDbContext _dbContext;
    public GetQueries(AppDbContext dbContext)
        => _dbContext = dbContext;
    
    public async Task<PagedResult<Projection>> GetGamePlatformAccountsAsync(PaginationOptions pagination, CancellationToken cancellationToken)
        => await (
                from gamePlatformAccount in _dbContext.GamePlatformAccounts
                join gamePlatform in _dbContext.GamePlatforms
                    on gamePlatformAccount.GamePlatformId equals gamePlatform.Id
                select new Projection(
                    gamePlatformAccount.Id,
                    gamePlatformAccount.GamePlatformId,
                    gamePlatform.Name,
                    gamePlatformAccount.PlatformAccountId)
                )
            .ToPaginatedResultAsync(pagination, cancellationToken);
            
}