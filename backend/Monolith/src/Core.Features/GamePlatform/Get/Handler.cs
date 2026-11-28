using Core.Application.Pagination;

namespace Core.Features.GamePlatform.Get;

public sealed class Handler
{
    private readonly IGamePlatformQueries _queries;
    
    public Handler(IGamePlatformQueries queries)
        => _queries = queries;

    public async Task<PagedResult<Projection>> Handle(Query query, CancellationToken cancellationToken)
        => await _queries.GetGamePlatformsAsync(query.Pagination, cancellationToken);
}