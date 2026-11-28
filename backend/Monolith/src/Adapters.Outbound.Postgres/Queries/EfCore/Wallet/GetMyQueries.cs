using Adapters.Outbound.Postgres.DbContext;
using Core.Features.Wallet.GetMyBalance;
using Microsoft.EntityFrameworkCore;

namespace Adapters.Outbound.Postgres.Queries.EfCore.Wallet;

public sealed class GetMyQueries : IMyWalletQueries
{
    private readonly AppDbContext _dbContext;
    
    public GetMyQueries(AppDbContext dbContext)
        => _dbContext = dbContext;
    
    public async Task<Projection?> GetMyBalanceAsync(Guid accountId, CancellationToken cancellationToken)
        => await (from wallet in _dbContext.Wallets.AsNoTracking()
            where wallet.AccountId == accountId
            select new Projection(wallet.Balance))
            .FirstOrDefaultAsync(cancellationToken);
}