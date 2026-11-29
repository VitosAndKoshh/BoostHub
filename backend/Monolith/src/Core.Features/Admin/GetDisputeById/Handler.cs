namespace Core.Features.Admin.GetDisputeById;

public sealed class Handler
{
    private readonly IGetDisputeByIdQueries _queries;
    public Handler(IGetDisputeByIdQueries queries)
        => _queries = queries;
    
    public async Task<Projection?> Handle(Query query, CancellationToken cancellationToken)
        => await _queries.GetDisputeByIdAsync(query.OrderId, cancellationToken);
}
