using Adapters.Inbound.Http.Abstractions;
using Adapters.Inbound.Http.Authorization;
using Adapters.Inbound.Http.Contracts;
using Core.Application.Pagination;
using Core.Domain.Account;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Wolverine;

namespace Core.Features.Admin.GetDisputes;

public sealed class Endpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("api/v1/admin/order-disputes", async (
            [FromServices] IMessageBus bus,
            [AsParameters] PaginationRequest request,
            CancellationToken cancellationToken) =>
        {
            var query = new Query(request.ToOptions());
            var result = await bus.InvokeAsync<PagedResult<Projection>>(query, cancellationToken);
            return new PagedResponse<Projection>(result);
        })
        .RequireRoles(CommonAccountRole.Admin)
        .WithTags("Admin")
        .WithName("GetOrderDisputes")
        .WithSummary("Get order disputes")
        .WithDescription("Returns a paginated list of order completion disputes for administrative review.")
        .Produces<PagedResponse<Projection>>()
        .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
        .Produces<ErrorResponse>(StatusCodes.Status403Forbidden);
    }
}
