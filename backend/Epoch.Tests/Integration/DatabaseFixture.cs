using Testcontainers.PostgreSql;
using Xunit;

namespace Epoch.Tests.Integration;

/// <summary>
/// Shared TimescaleDB container and API factory for the integration collection.
/// Spun up once, reused across test classes; each test resets the data.
/// </summary>
public class DatabaseFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder()
        .WithImage("timescale/timescaledb:latest-pg16")
        .WithDatabase("epoch")
        .WithUsername("epoch")
        .WithPassword("epoch")
        .Build();

    public EpochApiFactory Factory { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        await _container.StartAsync();
        Factory = new EpochApiFactory(_container.GetConnectionString());

        // Force the host (and startup migrations) to build once up front.
        _ = Factory.Services;
    }

    public async Task DisposeAsync()
    {
        await Factory.DisposeAsync();
        await _container.DisposeAsync();
    }
}

[CollectionDefinition("integration")]
public class IntegrationCollection : ICollectionFixture<DatabaseFixture>;
