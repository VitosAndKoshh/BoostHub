using Adapters.Inbound.Http.Abstractions;
using Adapters.Inbound.Http.Authorization;
using Adapters.Inbound.Http.Contracts;
using Adapters.Inbound.Http.Extensions;
using Core.Abstractions.Results;
using Core.Application.Pagination;
using Core.Domain.Account;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Wolverine;

namespace Core.Features.BoostRequest.GetMy;

public sealed class Endpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("api/v1/customers/boost-requests", async (
            [FromServices] IMessageBus bus,
            [AsParameters] PaginationRequest request,
            CancellationToken cancellationToken) =>
        {
            var result = await bus.InvokeAsync<ResultBase<PagedResult<Projection>>>(
                new Query(request.ToOptions()), cancellationToken);

            return result.ToResponse(
                projection => new PagedResponse<Projection>(projection));
        })
        .RequireRoles(CommonAccountRole.Customer)
        .WithTags("Boost Requests")
        .WithName("GetMyBoostRequests")
        .WithSummary("Get the current customer's boost requests")
        .Produces<PagedResponse<Projection>>()
        .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
        .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound);
    }
}
