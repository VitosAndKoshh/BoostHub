using Adapters.Outbound.Postgres.DbContext;
using Core.Application.Ports.Persistence.Repositories;
using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Adapters.Outbound.Postgres.Repositories;

public sealed class OrderConfirmationRepository : IOrderConfirmationRepository
{
    private readonly AppDbContext _dbContext;
    
    public OrderConfirmationRepository(AppDbContext dbContext)
        => _dbContext = dbContext;
    
    public async Task<OrderConfirmationEntity?> GetByOrderIdAsync(Guid orderId, CancellationToken cancellationToken)
        => await _dbContext.OrderConfirmations.FirstOrDefaultAsync(x => x.OrderId == orderId, cancellationToken);
}