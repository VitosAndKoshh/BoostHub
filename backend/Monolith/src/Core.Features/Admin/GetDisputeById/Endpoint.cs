using Adapters.Inbound.Http.Abstractions;
using Adapters.Inbound.Http.Authorization;
using Adapters.Inbound.Http.Contracts;
using Adapters.Inbound.Http.Extensions;
using Core.Abstractions.Results;
using Core.Domain.Account;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Wolverine;

namespace Core.Features.Admin.GetDisputeById;

public sealed class Endpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("api/v1/admin/order-disputes/{orderId:guid}", async (
            [FromServices] IMessageBus bus,
            [FromRoute] Guid orderId,
            CancellationToken cancellationToken) =>
        {
            var result = await bus.InvokeAsync<ResultBase<Projection>>(
                new Query(orderId), cancellationToken);
            return result.ToResponse();
        })
        .RequireRoles(CommonAccountRole.Admin)
        .WithTags("Admin")
        .WithName("GetOrderDisputeById")
        .WithSummary("Get an order dispute")
        .WithDescription("Returns a single order completion dispute for administrative review.")
        .Produces<Projection>()
        .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
        .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound);
    }
}
