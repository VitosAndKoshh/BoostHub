using Adapters.Outbound.Postgres.DbContext;
using Core.Application.Ports.Persistence.Repositories;
using Core.Domain.BoostRequest;
using JasperFx.Events.Documents;

namespace Adapters.Outbound.Postgres.Repositories;

public sealed class BoostRequestRepository : IBoostRequestRepository
{
    private readonly AppDbContext _dbContext;
    public BoostRequestRepository(AppDbContext dbContext)
        => _dbContext = dbContext;
    
    public async Task<BoostRequestEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => await _dbContext.BoostRequests
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task AddAsync(BoostRequestEntity boostRequest, CancellationToken cancellationToken)
        => await _dbContext.BoostRequests.AddAsync(boostRequest, cancellationToken);

    public async Task<bool> IsOwnedByCustomerAsync(
        Guid boostRequestId, Guid customerId, CancellationToken cancellationToken)
        => await _dbContext.BoostRequests
            .AnyAsync(x => x.Id == boostRequestId && x.CustomerId == customerId, cancellationToken);
}