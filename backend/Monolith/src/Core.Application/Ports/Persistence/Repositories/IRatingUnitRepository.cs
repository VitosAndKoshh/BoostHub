using Core.Domain.Entities;

namespace Core.Application.Ports.Persistence.Repositories;

public interface IRatingUnitRepository
{
    Task AddAsync(RatingUnitEntity ratingUnit, CancellationToken cancellationToken);
}