using Core.Domain.BoostRequest;

namespace Core.Application.Ports.Persistence.Repositories;

public interface IBoostRequestRepository
{
    Task<BoostRequestEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task AddAsync(BoostRequestEntity boostRequest, CancellationToken cancellationToken);
    Task<bool> IsOwnedByCustomerAsync(Guid boostRequestId, Guid customerId, CancellationToken cancellationToken);
}