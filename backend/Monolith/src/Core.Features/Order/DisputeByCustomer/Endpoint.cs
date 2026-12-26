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

namespace Core.Features.Order.DisputeByCustomer;

public sealed class Endpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("api/v1/customer/orders/{orderId:guid}/dispute", async (
            [FromServices] IMessageBus bus,
            [FromRoute] Guid orderId,
            [FromBody] Request request,
            CancellationToken cancellationToken) =>
        {
            var result = await bus.InvokeAsync<ResultBase>(
                new Command(orderId, request.Reason), cancellationToken);
            return result.ToResponse();
        })
        .RequireRoles(CommonAccountRole.Customer)
        .WithTags("Orders")
        .WithName("RaiseOrderDisputeByCustomer")
        .WithSummary("Raise a dispute for an order as a customer")
        .WithDescription("""
                         Allows the customer associated with an order to raise a dispute.

                         A dispute can only be raised for an order with the InProgress status.
                         Raising a dispute changes the order status to Disputed and creates a
                         dispute record containing the reason and the initiating account.

                         Only the customer who owns the order can raise a dispute.
                         """)
        .Produces(StatusCodes.Status200OK)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
        .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
        .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
        .Produces<ErrorResponse>(StatusCodes.Status409Conflict);
    }
}
