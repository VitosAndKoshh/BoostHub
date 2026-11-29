namespace Core.Features.BoostRequest.GetById;

public interface IGetByIdQueries
{
    Task<Projection?> GetBoostRequestByIdAsync(
        Guid boostRequestId,
        CancellationToken cancellationToken);
}
