using Core.Application.Pagination;

namespace Core.Features.RatingUnit.Get;

public sealed class Handler
{
    private readonly IGetRatingUnitQueries _queries;
    
    public Handler(IGetRatingUnitQueries queries)
        => _queries = queries;
    
    public async Task<PagedResult<Projection>> Handle(Query query, CancellationToken cancellationToken)
        => await _queries.GetRatingUnitsAsync(query.Pagination, cancellationToken);  
}