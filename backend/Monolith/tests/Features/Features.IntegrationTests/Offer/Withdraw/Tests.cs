using System.Net;
using Adapters.Outbound.Postgres.DbContext;
using Core.Domain.Offer;
using Testing.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
namespace Features.IntegrationTests.Offer.Withdraw;
[Collection(PostgresCollection.SchemeName)] public sealed class Tests(PostgresFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact]
    public async Task Booster_can_withdraw_own_pending_offer()
    {
        var scenario = await CreateOfferScenarioAsync();
        using var client = CreateClient(scenario.Booster);
        Assert.Equal(HttpStatusCode.OK, (await client.PutAsync($"/api/v1/offers/{scenario.Offer.Id}/withdraw", null)).StatusCode);
        await using var scope = Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.Equal(OfferStatus.Withdrawn, await db.Offers.Where(x => x.Id == scenario.Offer.Id).Select(x => x.Status).SingleAsync());
    }

    [Fact] public async Task Anonymous_offer_withdrawal_is_unauthorized() { using var c = CreateAnonymousClient(); Assert.Equal(HttpStatusCode.Unauthorized, (await c.PutAsync($"/api/v1/offers/{Guid.NewGuid()}/withdraw", null)).StatusCode); }
}
