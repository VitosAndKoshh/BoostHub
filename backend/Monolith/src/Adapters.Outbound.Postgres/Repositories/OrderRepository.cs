using Adapters.Outbound.Postgres.DbContext;
using Core.Application.Ports.Persistence.Repositories;
using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Adapters.Outbound.Postgres.Repositories;

public sealed class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _dbContext;
    public OrderRepository(AppDbContext dbContext)
        => _dbContext = dbContext;
    
    public async Task<OrderEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => await _dbContext.Orders.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task AddAsync(OrderEntity order, CancellationToken cancellationToken)
        => await _dbContext.Orders.AddAsync(order, cancellationToken);
}