using System.Net;
using Core.Domain.Account;
using Testing.Infrastructure.Database;
namespace Features.IntegrationTests.Order.GetMyByBooster;
[Collection(PostgresCollection.SchemeName)] public sealed class Tests(PostgresFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact] public async Task Booster_can_list_orders() { using var c = CreateClient(await CreateUserAsync(CommonAccountRole.Booster, createBooster: true)); Assert.Equal(HttpStatusCode.OK, (await c.GetAsync("/api/v1/booster/orders?page=1&size=20")).StatusCode); }
}
