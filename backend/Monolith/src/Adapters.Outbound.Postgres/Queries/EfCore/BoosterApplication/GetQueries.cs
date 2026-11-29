using Adapters.Outbound.Postgres.DbContext;
using Adapters.Outbound.Postgres.Queries.EfCore.Extensions;
using Core.Application.Pagination;
using Core.Features.Admin.GetBoosterApplications;
using Microsoft.EntityFrameworkCore;

namespace Adapters.Outbound.Postgres.Queries.EfCore.BoosterApplication;

public sealed class GetQueries : IBoosterApplicationsQueries
{
    private readonly AppDbContext _dbContext;
    
    public GetQueries(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<PagedResult<Projection>> GetBoosterApplicationsAsync(
        PaginationOptions pagination, CancellationToken cancellationToken)
        => await (
                from application in _dbContext.BoosterApplications.AsNoTracking()
                join booster in _dbContext.Boosters.AsNoTracking()
                    on application.BoosterId equals booster.Id
                orderby application.CreatedAt descending, application.Id
                select new Projection(
                    application.Id,
                    application.Status,
                    booster.Nickname,
                    booster.DiscordNickname,
                    application.CreatedAt)
            ).ToPaginatedResultAsync(pagination, cancellationToken);
}
