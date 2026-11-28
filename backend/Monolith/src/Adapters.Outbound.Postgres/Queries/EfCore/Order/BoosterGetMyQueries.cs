using Adapters.Outbound.Postgres.DbContext;
using Adapters.Outbound.Postgres.Queries.EfCore.Extensions;
using Core.Application.Pagination;
using Core.Features.Order.GetMyByBooster;
using Microsoft.EntityFrameworkCore;

namespace Adapters.Outbound.Postgres.Queries.EfCore.Order;

public sealed class BoosterGetMyQueries : IGetMyQueries
{
    private readonly AppDbContext _dbContext;
    
    public BoosterGetMyQueries(AppDbContext dbContext)
        => _dbContext = dbContext;
    
    public async Task<PagedResult<Projection>> GetMyByBoosterOrdersAsync(
        Guid id, PaginationOptions pagination, CancellationToken cancellationToken)
        => await (
                from order in _dbContext.Orders.AsNoTracking()
                join confirmation in _dbContext.OrderConfirmations.AsNoTracking()
                    on order.Id equals confirmation.OrderId into confirmations
                from confirmation in confirmations.DefaultIfEmpty()
                join dispute in _dbContext.OrderDisputes.AsNoTracking()
                    on order.Id equals dispute.OrderId into disputes
                from dispute in disputes.DefaultIfEmpty()
                where order.BoosterId == id
                orderby order.CreatedAt descending, order.Id
                select new Projection(
                    order.Id,
                    order.Status,
                    order.CreatedAt,
                    order.StartedAt,
                    dispute == null ? null : dispute.CreatedAt,
                    order.CompletedAt,
                    order.CancelledAt,
                    order.AgreedPrice.Amount,
                    (int)order.MaxCompletionDuration.Value.TotalMinutes,
                    order.CustomerId,
                    confirmation == null ? null : confirmation.BoosterConfirmedAt,
                    confirmation == null ? null : confirmation.CustomerConfirmedAt,
                    dispute == null ? null : dispute.Reason))
            .ToPaginatedResultAsync(pagination, cancellationToken);
}
