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

namespace Core.Features.Order.GetMyByCustomer;

public sealed class Endpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("api/v1/customer/orders", async (
            [FromServices] IMessageBus bus,
            [AsParameters] PaginationRequest request,
            CancellationToken cancellationToken) =>
        {
            var query = new Query(request.ToOptions());
            var result = await bus.InvokeAsync<ResultBase<PagedResult<Projection>>>(query, cancellationToken);
            return result.ToResponse(pagedResult => new PagedResponse<Projection>(pagedResult));
        })
        .RequireRoles(CommonAccountRole.Customer)
        .WithTags("Orders")
        .WithName("GetMyCustomerOrders")
        .WithSummary("Get my orders as a customer")
        .WithDescription(
            "Returns a paginated list of orders assigned to the currently authenticated customer. " +
            "Only accounts with the Customer role and an active Customer profile can access this endpoint.")
        .Produces<PagedResponse<Projection>>()
        .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
        .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound);
    }
}