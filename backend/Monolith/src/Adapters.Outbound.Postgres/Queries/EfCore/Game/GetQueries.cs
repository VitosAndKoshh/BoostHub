using Adapters.Outbound.Postgres.DbContext;
using Adapters.Outbound.Postgres.Queries.EfCore.Extensions;
using Core.Application.Pagination;
using Core.Features.Game.Get;
using Microsoft.EntityFrameworkCore;

namespace Adapters.Outbound.Postgres.Queries.EfCore.Game;

public sealed class GetQueries : IGetGamesQueries
{
    private readonly AppDbContext _dbContext;
    
    public GetQueries(AppDbContext dbContext)
        => _dbContext = dbContext;
    
    public async Task<PagedResult<Projection>> GetGamesAsync(PaginationOptions pagination, CancellationToken cancellationToken)
        => await (
                from game in _dbContext.Games.AsNoTracking()
                orderby game.Name, game.Id
                select new Projection(
                    game.Id,
                    game.Name))
            .ToPaginatedResultAsync(pagination, cancellationToken);
}
