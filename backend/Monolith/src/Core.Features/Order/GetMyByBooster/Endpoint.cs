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

namespace Core.Features.Order.GetMyByBooster;

public sealed class Endpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("api/v1/booster/orders", async (
                [FromServices] IMessageBus bus,
                [AsParameters] PaginationRequest request,
                CancellationToken cancellationToken) =>
            {
                var query = new Query(request.ToOptions());
                var result = await bus.InvokeAsync<ResultBase<PagedResult<Projection>>>(query, cancellationToken);
                return result.ToResponse(pagedResult => new PagedResponse<Projection>(pagedResult));
            })
            .RequireRoles(CommonAccountRole.Booster)
            .WithTags("Orders")
            .WithName("GetMyBoosterOrders")
            .WithSummary("Get my orders as a booster")
            .WithDescription(
                "Returns a paginated list of orders assigned to the currently authenticated booster. " +
                "Only accounts with the Booster role and an active Booster profile can access this endpoint.")
            .Produces<PagedResponse<Projection>>()
            .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);
    }
}