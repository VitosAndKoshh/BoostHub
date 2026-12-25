using System.Net;
using System.Net.Http.Json;
using Adapters.Outbound.Postgres.DbContext;
using Core.Domain.Account;
using Core.Domain.Offer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testing.Infrastructure.Database;
namespace Features.IntegrationTests.Offer.Create;
[Collection(PostgresCollection.SchemeName)] public sealed class Tests(PostgresFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact]
    public async Task Approved_booster_can_create_offer_and_it_is_persisted()
    {
        var customer = await CreateUserAsync(CommonAccountRole.Customer, createCustomer: true);
        var booster = await CreateApprovedBoosterAsync();
        var unit = await CreateRatingUnitAsync("Offer Create Rating");
        var game = await CreateGameAsync(unit.Id, "offer-create-game", "Offer Create Game");
        var request = await CreateBoostRequestAsync(customer, game.Id, unit.Id);
        using var client = CreateClient(booster);

        var response = await client.PostAsJsonAsync("/api/v1/offers", new
        {
            boostRequestId = request.Id,
            priceAmount = 15,
            description = "Complete the request",
            maxCompletionDuration = 180
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        await using var scope = Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var offer = await db.Offers.SingleAsync(x => x.BoostRequestId == request.Id);
        Assert.Equal(booster.BoosterId, offer.BoosterId);
        Assert.Equal(15, offer.Price.Amount);
        Assert.Equal(OfferStatus.Pending, offer.Status);
    }

    [Fact] public async Task Anonymous_offer_creation_is_unauthorized() { using var c = CreateAnonymousClient(); Assert.Equal(HttpStatusCode.Unauthorized, (await c.PostAsJsonAsync("/api/v1/offers", new { boostRequestId = Guid.NewGuid(), priceAmount = 1, description = "x", maxCompletionDuration = 1 })).StatusCode); }
}
