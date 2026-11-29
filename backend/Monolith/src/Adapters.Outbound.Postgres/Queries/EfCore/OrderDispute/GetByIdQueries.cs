using Adapters.Outbound.Postgres.DbContext;
using Core.Features.Admin.GetDisputeById;
using Microsoft.EntityFrameworkCore;

namespace Adapters.Outbound.Postgres.Queries.EfCore.OrderDispute;

public sealed class GetByIdQueries : IGetDisputeByIdQueries
{
    private readonly AppDbContext _dbContext;
    public GetByIdQueries(AppDbContext dbContext)
        => _dbContext = dbContext;

    public async Task<Projection?> GetDisputeByIdAsync(Guid orderId, CancellationToken cancellationToken)
        => await (
                from dispute in _dbContext.OrderDisputes.AsNoTracking()
                join order in _dbContext.Orders.AsNoTracking()
                    on dispute.OrderId equals order.Id
                join customer in _dbContext.Customers.AsNoTracking()
                    on order.CustomerId equals customer.Id
                join booster in _dbContext.Boosters.AsNoTracking()
                    on order.BoosterId equals booster.Id
                where dispute.OrderId == orderId
                orderby dispute.CreatedAt descending, dispute.Id
                select new Projection(
                    dispute.Id,
                    dispute.Status,
                    dispute.CreatedAt,
                    dispute.Reason,
                    dispute.InitiatedByAccountId,
                    dispute.Resolution,
                    dispute.ResolvedAt,
                    dispute.ResolvedByAccountId,
                    order.Id,
                    order.Status,
                    order.CreatedAt,
                    order.StartedAt,
                    order.CompletedAt,
                    order.CancelledAt,
                    order.AgreedPrice,
                    order.MaxCompletionDuration,
                    order.CustomerId,
                    customer.Nickname.Value,
                    order.BoosterId,
                    booster.Nickname.Value))
            .FirstOrDefaultAsync(cancellationToken);
}
