using Adapters.Outbound.Postgres.DbContext;
using Core.Application.Ports.Persistence.Repositories;
using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Adapters.Outbound.Postgres.Repositories;

public sealed class OrderDisputingRepository : IOrderDisputingRepository
{
    private readonly AppDbContext _dbContext;
    
    public OrderDisputingRepository(AppDbContext dbContext)
        => _dbContext = dbContext;
    
    public async Task<OrderDisputeEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => await _dbContext.OrderDisputes.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<OrderDisputeEntity?> GetByOrderIdAsync(Guid orderId, CancellationToken cancellationToken)
        => await _dbContext.OrderDisputes.FirstOrDefaultAsync(x => x.OrderId == orderId, cancellationToken);

    public async Task<bool> IsDisputedAsync(Guid orderId, CancellationToken cancellationToken)
        => await _dbContext.OrderDisputes.AnyAsync(x => x.OrderId == orderId, cancellationToken);

    public async Task AddAsync(OrderDisputeEntity orderDispute, CancellationToken cancellationToken)
        => await _dbContext.OrderDisputes.AddAsync(orderDispute, cancellationToken);
}