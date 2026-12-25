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

namespace Core.Features.Offer.Reject;

public sealed class Endpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("api/v1/offers/{offerId}/reject", async (
                [FromServices] IMessageBus bus,
                [FromRoute] Guid offerId,
                CancellationToken cancellationToken
            ) =>
            {
                var command = new Command(offerId);
                var result = await bus.InvokeAsync<ResultBase>(command, cancellationToken);
                return result.ToResponse();
            })
            .RequireRoles(CommonAccountRole.Customer)
            .WithTags("Offers")
            .WithName("RejectOffer")
            .WithSummary("Reject an offer")
            .WithDescription(
                "Reject an offer for the current customer's boost request. " +
                "Only the customer who owns the associated boost request can reject the offer. " +
                "The offer must be available for rejection.")
            .Produces(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status409Conflict)
            .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);
    }
}