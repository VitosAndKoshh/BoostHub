using Core.Application.Pagination;

namespace Core.Features.Game.Get;

public sealed class Handler
{
    private readonly IGetGamesQueries _queries;
    
    public Handler(IGetGamesQueries queries)
        => _queries = queries;

    public async Task<PagedResult<Projection>> Handle(Query query, CancellationToken cancellationToken)
        => await _queries.GetGamesAsync(query.Pagination, cancellationToken);
}