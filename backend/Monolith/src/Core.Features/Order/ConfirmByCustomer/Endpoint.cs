using Adapters.Inbound.Http.Abstractions;
using Adapters.Inbound.Http.Authorization;
using Adapters.Inbound.Http.Extensions;
using Adapters.Inbound.Http.Contracts;
using Core.Abstractions.Results;
using Core.Domain.Account;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Wolverine;

namespace Core.Features.Order.ConfirmByCustomer;

public sealed class Endpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("api/v1/customer/orders/{orderId:guid}/confirm", async (
            [FromServices] IMessageBus bus,
            [FromRoute] Guid orderId,
            CancellationToken cancellationToken) =>
        {
            var result = await bus.InvokeAsync<ResultBase>(
                new Command(orderId), cancellationToken);
            return result.ToResponse();
        })
        .RequireRoles(CommonAccountRole.Customer)
        .WithTags("Orders")
        .WithName("ConfirmOrderCompletionByCustomer")
        .WithSummary("Confirm order completion as a customer")
        .WithDescription(
            "Allows the customer participating in an order to confirm its completion. " +
            "The order is marked as completed once both the customer and booster have confirmed. " +
            "Confirmation is not allowed if the order is already completed, cancelled, or disputed.")
        .Produces(StatusCodes.Status200OK)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
        .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
        .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
        .Produces<ErrorResponse>(StatusCodes.Status409Conflict);
    }
}
