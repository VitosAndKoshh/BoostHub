using Core.Abstractions.Results;
using Core.Application.Pagination;
using Core.Features.Services;

namespace Core.Features.Order.GetMyByBooster;

public sealed class Handler
{
    private readonly IGetMyQueries _queries;
    private readonly CurrentUserService _currentUserService;

    public Handler(IGetMyQueries queries, CurrentUserService currentUserService)
    {
        _queries = queries;
        _currentUserService = currentUserService;
    }

    public async Task<ResultBase<PagedResult<Projection>>> Handle(Query query, CancellationToken cancellationToken)
    {
        var boosterResult = await _currentUserService.GetActiveBoosterAsync(cancellationToken);
        
        if (boosterResult.IsFailure)
            return boosterResult.Error!;

        return await _queries.GetMyByBoosterOrdersAsync(
            boosterResult.Value!.Id,
            query.Pagination,
            cancellationToken);
    }
}