using System.Net;
using Core.Domain.Account;
using Testing.Infrastructure.Database;
namespace Features.IntegrationTests.Order.GetMyByCustomer;
[Collection(PostgresCollection.SchemeName)] public sealed class Tests(PostgresFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact] public async Task Customer_can_list_orders() { using var c = CreateClient(await CreateUserAsync(CommonAccountRole.Customer, createCustomer: true)); Assert.Equal(HttpStatusCode.OK, (await c.GetAsync("/api/v1/customer/orders?page=1&size=20")).StatusCode); }
}
