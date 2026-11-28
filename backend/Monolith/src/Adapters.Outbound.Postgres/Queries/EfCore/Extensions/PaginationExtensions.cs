using Core.Application.Pagination;
using Microsoft.EntityFrameworkCore;

namespace Adapters.Outbound.Postgres.Queries.EfCore.Extensions;

public static class PaginationExtensions
{
    public static async Task<PagedResult<T>> ToPaginatedResultAsync<T>(
        this IQueryable<T> query,
        PaginationOptions pagination,
        CancellationToken cancellationToken)
    {
        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip(pagination.Offset)
            .Take(pagination.Size)
            .ToListAsync(cancellationToken);

        return new PagedResult<T>(
            items,
            totalCount,
            pagination.Page,
            pagination.Size);
    }
}