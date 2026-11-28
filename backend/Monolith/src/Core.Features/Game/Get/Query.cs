using Core.Application.Pagination;

namespace Core.Features.Game.Get;

public sealed record Query(PaginationOptions Pagination);