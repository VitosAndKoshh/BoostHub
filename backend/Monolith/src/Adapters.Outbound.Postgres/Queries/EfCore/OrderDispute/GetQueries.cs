using Adapters.Outbound.Postgres.DbContext;
using Adapters.Outbound.Postgres.Queries.EfCore.Extensions;
using Core.Application.Pagination;
using Core.Features.Admin.GetDisputes;
using Microsoft.EntityFrameworkCore;

namespace Adapters.Outbound.Postgres.Queries.EfCore.OrderDispute;

public sealed class GetQueries : IGetDisputesQueries
{
    private readonly AppDbContext _dbContext;
    public GetQueries(AppDbContext dbContext)
        => _dbContext = dbContext;
    
    public async Task<PagedResult<Projection>> GetDisputesAsync(PaginationOptions pagination, CancellationToken cancellationToken)
        => await (
                from dispute in _dbContext.OrderDisputes.AsNoTracking()
                join order in _dbContext.Orders.AsNoTracking()
                    on dispute.OrderId equals order.Id
                join customer in _dbContext.Customers.AsNoTracking()
                    on order.CustomerId equals customer.Id
                join booster in _dbContext.Boosters.AsNoTracking()
                    on order.BoosterId equals booster.Id
                orderby dispute.CreatedAt descending, dispute.Id
                select new Projection(
                    dispute.Id,
                    order.Id,
                    order.Status,
                    dispute.Status,
                    dispute.CreatedAt,
                    dispute.Reason,
                    dispute.InitiatedByAccountId,
                    dispute.InitiatedByAccountId == customer.AccountId
                        ? customer.Nickname.Value
                        : booster.Nickname.Value,
                    order.CustomerId,
                    customer.Nickname.Value,
                    order.BoosterId,
                    booster.Nickname.Value,
                    dispute.Resolution,
                    dispute.ResolvedAt,
                    dispute.ResolvedByAccountId))
            .ToPaginatedResultAsync(pagination, cancellationToken);
}
