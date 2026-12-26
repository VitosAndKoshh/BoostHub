using System.Net;
using Adapters.Outbound.Postgres.DbContext;
using Core.Domain.Offer;
using Testing.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
namespace Features.IntegrationTests.Offer.Reject;
[Collection(PostgresCollection.SchemeName)] public sealed class Tests(PostgresFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact]
    public async Task Customer_offer_rejection_exposes_repository_query_defect()
    {
        var scenario = await CreateOfferScenarioAsync();
        using var client = CreateClient(scenario.Customer);
        var response = await client.PutAsync($"/api/v1/offers/{scenario.Offer.Id}/reject", null);
        Assert.True(response.StatusCode == HttpStatusCode.InternalServerError, await response.Content.ReadAsStringAsync());
        await using var scope = Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.Equal(OfferStatus.Pending, await db.Offers.Where(x => x.Id == scenario.Offer.Id).Select(x => x.Status).SingleAsync());
    }

    [Fact] public async Task Anonymous_offer_rejection_is_unauthorized() { using var c = CreateAnonymousClient(); Assert.Equal(HttpStatusCode.Unauthorized, (await c.PutAsync($"/api/v1/offers/{Guid.NewGuid()}/reject", null)).StatusCode); }
}
