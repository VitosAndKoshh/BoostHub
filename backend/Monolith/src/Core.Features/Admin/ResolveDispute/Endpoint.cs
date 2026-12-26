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

namespace Core.Features.Admin.ResolveDispute;

public sealed class Endpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("api/v1/admin/order-disputes/{orderId:guid}/resolve", async (
            [FromServices] IMessageBus bus,
            [FromRoute] Guid orderId,
            [FromBody] Request request,
            CancellationToken cancellationToken) =>
        {
            var result = await bus.InvokeAsync<ResultBase>(
                new Command(orderId, request.Resolution), cancellationToken);
            return result.ToResponse();
        })
        .RequireRoles(CommonAccountRole.Admin)
        .WithTags("Admin")
        .WithName("ResolveOrderDispute")
        .WithSummary("Resolve an order dispute")
        .WithDescription("""
                         Allows an administrator to resolve a pending order dispute.

                         The administrator must choose one of the following resolutions:

                         - CancelOrder: cancels the disputed order.
                         - CompleteOrder: marks the disputed order as completed.

                         Resolving a dispute updates both the dispute resolution details
                         and the associated order status.
                         A dispute can only be resolved once.
                         """)
        .Produces(StatusCodes.Status200OK)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
        .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
        .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
        .Produces<ErrorResponse>(StatusCodes.Status409Conflict);
    }
}
