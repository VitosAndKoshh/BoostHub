namespace Core.Features.Admin.GetDisputeById;

public interface IGetDisputeByIdQueries
{
    Task<Projection?> GetDisputeByIdAsync(
        Guid orderId,
        CancellationToken cancellationToken);
}
