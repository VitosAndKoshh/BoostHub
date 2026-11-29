using Core.Abstractions.Results;
using Core.Application.Pagination;
using Core.Application.Ports.Persistence.Repositories;
using Core.Features.Services;

namespace Core.Features.GameAccount.My;

public sealed class Handler
{
    private readonly IMyGameAccountQueries _queries;
    private readonly CurrentUserService _currentUserService;

    public Handler(
        IMyGameAccountQueries queries,
        CurrentUserService currentUserService)
    {
        _queries = queries;
        _currentUserService = currentUserService;
    }

    public async Task<ResultBase<PagedResult<Projection>>> Handle(
        Query query, CancellationToken cancellationToken)
    {
        var accountResult = await _currentUserService.GetActiveAccountAsync(cancellationToken);
        if (accountResult.IsFailure)
            return accountResult.Error!;

        return await _queries.GetMyGameAccountsAsync(
            accountResult.Value!.Id,
            query.Pagination,
            cancellationToken);
    }
}
