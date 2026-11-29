using Core.Domain.Entities;

namespace Core.Application.Ports.Persistence.Repositories;

public interface IOrderConfirmationRepository
{
    Task<OrderConfirmationEntity?> GetByOrderIdAsync(Guid orderId, CancellationToken cancellationToken);
}