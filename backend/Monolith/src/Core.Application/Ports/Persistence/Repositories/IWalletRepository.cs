using Core.Domain.Wallet;

namespace Core.Application.Ports.Persistence.Repositories;

public interface IWalletRepository
{
    Task AddAsync(WalletEntity wallet, CancellationToken cancellationToken);
}