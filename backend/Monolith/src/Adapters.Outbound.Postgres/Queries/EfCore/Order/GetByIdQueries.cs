using Adapters.Outbound.Postgres.DbContext;
using Core.Features.Order.GetById;
using Microsoft.EntityFrameworkCore;

namespace Adapters.Outbound.Postgres.Queries.EfCore.Order;

public sealed class GetByIdQueries : IGetByIdQueries
{
    private readonly AppDbContext _dbContext;
    public GetByIdQueries(AppDbContext dbContext)
        => _dbContext = dbContext;
    
    public Task<Projection?> GetByIdAsync(Guid orderId, CancellationToken cancellationToken)
        => (
                from order in _dbContext.Orders.AsNoTracking()
                join booster in _dbContext.Boosters.AsNoTracking()
                    on order.BoosterId equals booster.Id
                join confirmation in _dbContext.OrderConfirmations.AsNoTracking()
                    on order.Id equals confirmation.OrderId into confirmations
                from confirmation in confirmations.DefaultIfEmpty()
                join dispute in _dbContext.OrderDisputes.AsNoTracking()
                    on order.Id equals dispute.OrderId into disputes
                from dispute in disputes.DefaultIfEmpty()
                where order.Id == orderId
                orderby dispute.CreatedAt descending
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
                    order.BoosterId,
                    booster.DiscordNickname.Nickname,
                    confirmation == null ? null : confirmation.BoosterConfirmedAt,
                    confirmation == null ? null : confirmation.CustomerConfirmedAt,
                    dispute == null ? null : dispute.Reason))
            .FirstOrDefaultAsync(cancellationToken);
}
