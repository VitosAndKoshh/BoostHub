using Adapters.Inbound.Http.Abstractions;
using Adapters.Inbound.Http.Contracts;
using Adapters.Inbound.Http.Extensions;
using Core.Abstractions.Results;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Wolverine;

namespace Core.Features.Wallet.GetMyBalance;

public sealed class Endpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("api/v1/wallet/my", async (
            [FromServices] IMessageBus bus,
            CancellationToken cancellationToken
            ) =>
        {
            var query = new Query();
            var result = await bus.InvokeAsync<ResultBase<Projection>>(query, cancellationToken);
            return result.ToResponse();
        })
        .RequireAuthorization()
        .WithTags("Wallet")
        .WithName("GetMyWalletBalance")
        .WithSummary("Get the current user's wallet balance")
        .WithDescription("Returns the balance of the current user's active account.")
        .Produces<Projection>()
        .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);
    }
}