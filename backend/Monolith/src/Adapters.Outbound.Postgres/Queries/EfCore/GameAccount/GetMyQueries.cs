using Adapters.Outbound.Postgres.DbContext;
using Adapters.Outbound.Postgres.Queries.EfCore.Extensions;
using Core.Application.Pagination;
using Core.Features.GameAccount.My;
using Microsoft.EntityFrameworkCore;

namespace Adapters.Outbound.Postgres.Queries.EfCore.GameAccount;

public sealed class GetMyQueries : IMyGameAccountQueries
{
    private readonly AppDbContext _dbContext;

    public GetMyQueries(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<PagedResult<Projection>> GetMyGameAccountsAsync(
        Guid accountId,
        PaginationOptions pagination,
        CancellationToken cancellationToken)
            => await ( 
                from gameAccount in _dbContext.GameAccounts.AsNoTracking()
                join platformAccount in _dbContext.GamePlatformAccounts
                    on gameAccount.GamePlatformAccountId equals platformAccount.Id
                join game in _dbContext.Games
                    on gameAccount.GameId equals game.Id
                join unit in _dbContext.RatingUnits
                    on gameAccount.Rating.UnitId equals unit.Id
                where platformAccount.AccountId == accountId
                orderby gameAccount.Id
                select new Projection(
                    gameAccount.Id,
                    gameAccount.GameId,
                    game.Name,
                    gameAccount.Rating.Value,
                    unit.Name)
            ).ToPaginatedResultAsync(pagination, cancellationToken);
}
