using Core.Application.Pagination;

namespace Core.Features.GamePlatformAccount.Get;

public sealed record Query(PaginationOptions Pagination);