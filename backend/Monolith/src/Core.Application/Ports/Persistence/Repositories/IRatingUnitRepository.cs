using Core.Domain.RatingUnit;

namespace Core.Application.Ports.Persistence.Repositories;

public interface IRatingUnitRepository
{
    Task AddAsync(RatingUnitEntity ratingUnit, CancellationToken cancellationToken);
}