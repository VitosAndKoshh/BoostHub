using Adapters.Outbound.Postgres.DbContext;
using Core.Application.Ports.Persistence.Repositories;
using Core.Domain.Entities;
using Core.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Adapters.Outbound.Postgres.Repositories;

public sealed class OfferRepository : IOfferRepository
{
    private readonly AppDbContext _dbContext;
    
    public OfferRepository(AppDbContext dbContext)
        => _dbContext = dbContext;

    public async Task<OfferEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => await _dbContext.Offers.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<IEnumerable<OfferEntity>> GetPendingByBoostRequestIdAsync(
        Guid boostRequestId, CancellationToken cancellationToken)
        => await _dbContext.Offers
            .Where(x => x.BoostRequestId == boostRequestId)
            .Where(x => x.Status == OfferStatus.Pending)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(OfferEntity offer, CancellationToken cancellationToken)
        => await _dbContext.Offers.AddAsync(offer, cancellationToken);
}