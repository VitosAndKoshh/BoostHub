using Core.Abstractions.Results;
using Core.Domain.Errors.Wallet;
using Core.Features.Services;

namespace Core.Features.Wallet.GetMyBalance;

public sealed class Handler
{
    private readonly IMyWalletQueries _queries;
    private readonly CurrentUserService _currentUserService;

    public Handler(IMyWalletQueries queries, CurrentUserService currentUserService)
    {
        _queries = queries;
        _currentUserService = currentUserService;       
    }

    public async Task<ResultBase<Projection>> Handle(Query query, CancellationToken cancellationToken)
    {
        var accountResult = await _currentUserService.GetActiveAccountAsync(cancellationToken);
        if (accountResult.IsFailure)
            return accountResult.Error!;

        var projection = await _queries.GetMyBalanceAsync(accountResult.Value!.Id, cancellationToken);
        if (projection is null)
            return WalletErrors.NotFound;
        return projection;       
    }
}