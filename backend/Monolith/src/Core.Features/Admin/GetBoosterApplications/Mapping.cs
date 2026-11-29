using Adapters.Inbound.Http.Contracts;
using Core.Application.Pagination;

namespace Core.Features.Admin.GetBoosterApplications;

public static class Mapping
{
    public static Query ToQuery(PaginationRequest request)
        => new Query(new PaginationOptions(request.Page, request.Size));
}