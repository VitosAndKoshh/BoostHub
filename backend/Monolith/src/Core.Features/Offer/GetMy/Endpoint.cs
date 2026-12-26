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

namespace Core.Features.Offer.GetMy;

public sealed class Endpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("api/v1/offers/my", async (
            [FromServices] IMessageBus bus,
            [AsParameters] PaginationRequest pagination,
            CancellationToken cancellationToken) =>
        {
            var query = new Query(pagination.ToOptions());
            var result = await bus.InvokeAsync<ResultBase<PagedResult<Projection>>>(query, cancellationToken);
            return result.ToResponse(pagedResult => new PagedResponse<Projection>(pagedResult));
        })
        .RequireRoles(CommonAccountRole.Booster)
        .WithTags("Offers")
        .WithName("GetMyOffers")
        .WithSummary("Get my offers")
        .WithDescription(
            "Returns paginated offers created by the current user's active booster account. " +
            "Only users with the Booster role and an active booster account can access this endpoint.")
        .Produces<PagedResponse<Projection>>()
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
        .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
        .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);;
    }
}