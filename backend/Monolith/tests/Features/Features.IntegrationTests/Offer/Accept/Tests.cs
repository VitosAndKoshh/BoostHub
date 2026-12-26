using System.Net;
using Adapters.Outbound.Postgres.DbContext;
using Core.Domain.BoostRequest;
using Core.Domain.Offer;
using Testing.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
namespace Features.IntegrationTests.Offer.Accept;
[Collection(PostgresCollection.SchemeName)] public sealed class Tests(PostgresFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact]
    public async Task Customer_offer_acceptance_exposes_repository_query_defect()
    {
        var scenario = await CreateOfferScenarioAsync();
        using var client = CreateClient(scenario.Customer);
        var response = await client.PutAsync($"/api/v1/offers/{scenario.Offer.Id}/accept", null);
        Assert.True(response.StatusCode == HttpStatusCode.InternalServerError, await response.Content.ReadAsStringAsync());
        await using var scope = Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.Equal(OfferStatus.Pending, await db.Offers.Where(x => x.Id == scenario.Offer.Id).Select(x => x.Status).SingleAsync());
        Assert.Equal(BoostRequestStatus.Open, await db.BoostRequests.Where(x => x.Id == scenario.BoostRequest.Id).Select(x => x.Status).SingleAsync());
        Assert.False(await db.Orders.AnyAsync(x => x.OfferId == scenario.Offer.Id && x.CustomerId == scenario.Customer.CustomerId));
    }

    [Fact] public async Task Anonymous_offer_acceptance_is_unauthorized() { using var c = CreateAnonymousClient(); Assert.Equal(HttpStatusCode.Unauthorized, (await c.PutAsync($"/api/v1/offers/{Guid.NewGuid()}/accept", null)).StatusCode); }
}
