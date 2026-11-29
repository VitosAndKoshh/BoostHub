namespace Core.Features.Wallet.GetMyBalance;

public interface IMyWalletQueries
{
    Task<Projection?> GetMyBalanceAsync(Guid accountId, CancellationToken cancellationToken);
}