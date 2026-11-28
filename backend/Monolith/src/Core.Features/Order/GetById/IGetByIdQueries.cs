namespace Core.Features.Order.GetById;

public interface IGetByIdQueries
{
    Task<Projection?> GetByIdAsync(Guid orderId, CancellationToken cancellationToken);
}