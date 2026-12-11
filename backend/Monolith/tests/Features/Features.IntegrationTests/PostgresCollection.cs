using Testing.Infrastructure.Database;

namespace Features.IntegrationTests;

[CollectionDefinition(SchemeName)]
public sealed class PostgresCollection : ICollectionFixture<PostgresFixture>
{
    public const string SchemeName = "Postgres";
}