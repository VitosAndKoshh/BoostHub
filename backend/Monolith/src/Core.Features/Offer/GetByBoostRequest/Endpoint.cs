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

namespace Core.Features.Offer.GetByBoostRequest;

public sealed class Endpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("api/v1/boost-requests/{boostRequestId}/offers", async (
            [FromServices] IMessageBus bus, 
            [FromRoute] Guid boostRequestId,
            [AsParameters] PaginationRequest pagination,
            CancellationToken cancellationToken) =>
        {
            var query = new Query(boostRequestId, pagination.ToOptions());
            var result = await bus.InvokeAsync<ResultBase<PagedResult<Projection>>>(query, cancellationToken);
            return result.ToResponse(pagedResult => new PagedResponse<Projection>(pagedResult));
        })
        .RequireRoles(CommonAccountRole.Customer)
        .WithTags("Offers")
        .WithName("GetOffersByBoostRequest")
        .WithSummary("Get offers by boost request")
        .WithDescription(
            "Returns paginated offers for a boost request. " +
            "Only the customer who owns the boost request can access its offers.")
        .Produces<PagedResponse<Projection>>()
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
        .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
        .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);
    }
}