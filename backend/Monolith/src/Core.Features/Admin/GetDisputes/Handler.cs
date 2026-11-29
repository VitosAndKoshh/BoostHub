using Core.Application.Pagination;

namespace Core.Features.Admin.GetDisputes;

public sealed class Handler
{
    private readonly IGetDisputesQueries _queries;
    
    public Handler(IGetDisputesQueries queries)
        => _queries = queries;
    
    public async Task<PagedResult<Projection>> Handle(Query query, CancellationToken cancellationToken)
        => await _queries.GetDisputesAsync(query.Pagination, cancellationToken);
}
