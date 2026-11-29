using Adapters.Inbound.Http.Abstractions;
using Adapters.Inbound.Http.Contracts;
using Adapters.Inbound.Http.Extensions;
using Core.Abstractions.Results;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Wolverine;

namespace Core.Features.Order.GetById;

public sealed class Endpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("api/v1/orders/{orderId:guid}", async (
            [FromServices] IMessageBus bus,
            [FromRoute] Guid orderId,
            CancellationToken cancellationToken) =>
        {
            var query = new Query(orderId);
            var result = await bus.InvokeAsync<ResultBase<Projection>>(query, cancellationToken);
            return result.ToResponse();
        })
        .RequireAuthorization()
        .WithTags("Orders")
        .WithName("GetOrderById")
        .WithSummary("Get order details")
        .WithDescription(
            "Returns detailed information about an order. " +
            "Only the customer or booster participating in the order can access it.")
        .Produces<Projection>()
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
        .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
        .Produces<ErrorResponse>(StatusCodes.Status403Forbidden);
    }
}