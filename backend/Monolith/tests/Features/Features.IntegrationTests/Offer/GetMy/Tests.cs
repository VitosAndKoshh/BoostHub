using System.Net;
using Core.Domain.Account;
using Testing.Infrastructure.Database;
namespace Features.IntegrationTests.Offer.GetMy;
[Collection(PostgresCollection.SchemeName)] public sealed class Tests(PostgresFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact] public async Task Owned_offer_list_exposes_time_span_projection_defect() { var scenario = await CreateOfferScenarioAsync(); using var c = CreateClient(scenario.Booster); var response = await c.GetAsync("/api/v1/offers/my?page=1&size=20"); Assert.True(response.StatusCode == HttpStatusCode.InternalServerError, await response.Content.ReadAsStringAsync()); }
}
