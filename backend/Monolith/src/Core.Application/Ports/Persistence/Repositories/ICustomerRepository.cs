using Core.Domain.Entities;

namespace Core.Application.Ports.Persistence.Repositories;

public interface ICustomerRepository
{
    Task<CustomerEntity?> GetByAccountIdAsync(Guid accountId, CancellationToken cancellationToken);
    Task AddAsync(CustomerEntity customer, CancellationToken cancellationToken);
}
