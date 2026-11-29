using Core.Application.Pagination;

namespace Core.Features.GamePlatformAccount.Get;

public sealed class Handler
{
    private readonly IGamePlatformAccountQueries _queries;
    
    public Handler(IGamePlatformAccountQueries queries)
        => _queries = queries;
    
    public async Task<PagedResult<Projection>> Handle (Query query, CancellationToken cancellationToken)
        => await _queries.GetGamePlatformAccountsAsync(query.Pagination, cancellationToken);   
}