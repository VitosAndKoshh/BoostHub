using Core.Domain.Entities;

namespace Core.Application.Ports.Persistence.Repositories;

public interface IOrderRepository
{
    Task<OrderEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task AddAsync(OrderEntity order, CancellationToken cancellationToken);
}