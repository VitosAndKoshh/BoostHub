using System.Net;
using Core.Domain.Account;
using Testing.Infrastructure.Database;
namespace Features.IntegrationTests.Order.GetById;
[Collection(PostgresCollection.SchemeName)] public sealed class Tests(PostgresFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact] public async Task Authenticated_user_getting_missing_order_receives_not_found() { using var c = CreateClient(await CreateUserAsync(CommonAccountRole.Customer, createCustomer: true)); Assert.Equal(HttpStatusCode.NotFound, (await c.GetAsync($"/api/v1/orders/{Guid.NewGuid()}")).StatusCode); }
}
