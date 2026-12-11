using Adapters.Outbound.Postgres.DbContext;
using Microsoft.EntityFrameworkCore;
using Migrations.Factories;
using Testcontainers.PostgreSql;
using Xunit;

namespace Testing.Infrastructure.Database;

public sealed class PostgresFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container =
        new PostgreSqlBuilder("postgres:17-alpine")
            .WithDatabase("boosthub_test")
            .WithUsername("postgres")
            .WithPassword("postgres")
            .Build();

    public string ConnectionString => _container.GetConnectionString();

    public async Task InitializeAsync()
    {
        await _container.StartAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(
                ConnectionString,
                npgsql => npgsql.MigrationsAssembly(
                    typeof(AppDbContextFactory).Assembly.FullName))
            .Options;

        await using var dbContext = new AppDbContext(options);

        await dbContext.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        await _container.DisposeAsync();
    }
}