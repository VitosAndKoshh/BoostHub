using Core.Domain.Entities;

namespace Core.Application.Ports.Persistence.Repositories;

public interface IOrderDisputingRepository
{
    Task<OrderDisputeEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<OrderDisputeEntity?> GetByOrderIdAsync(Guid orderId, CancellationToken cancellationToken);
    Task<bool> IsDisputedAsync(Guid orderId, CancellationToken cancellationToken);
    Task AddAsync(OrderDisputeEntity orderDispute, CancellationToken cancellationToken);   
}