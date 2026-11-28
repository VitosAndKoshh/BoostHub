using Core.Domain.Entities;

namespace Core.Application.Ports.Persistence.Repositories;

public interface IBoosterApplicationRepository
{
    Task <BoosterApplicationEntity?> GetByIdAsync(Guid applicationId, CancellationToken cancellationToken);
    Task<bool> HasActiveApplicationAsync(Guid boosterId, CancellationToken cancellationToken);
    Task<bool> PendingExistsAsync(Guid boosterId, CancellationToken cancellationToken);
    Task<int> GetRejectedApplicationsCountAsync(Guid boosterId, CancellationToken cancellationToken);
    Task AddAsync(BoosterApplicationEntity application, CancellationToken cancellationToken);
}
