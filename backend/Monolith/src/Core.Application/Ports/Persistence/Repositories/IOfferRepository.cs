using Core.Domain.Entities;

namespace Core.Application.Ports.Persistence.Repositories;

public interface IOfferRepository
{
    Task<OfferEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IEnumerable<OfferEntity>> GetPendingByBoostRequestIdAsync(Guid boostRequestId, CancellationToken cancellationToken);
    Task AddAsync(OfferEntity offer, CancellationToken cancellationToken);
}