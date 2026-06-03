using Epoch.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Epoch.Tests.Integration;

/// <summary>
/// Boots the real API against a Testcontainers PostgreSQL/TimescaleDB instance.
/// Background jobs are disabled so aggregation can be triggered deterministically
/// by tests. Configuration is supplied via environment variables because
/// Program reads it eagerly while building the host.
/// </summary>
public class EpochApiFactory : WebApplicationFactory<Program>
{
    public EpochApiFactory(string connectionString)
    {
        Environment.SetEnvironmentVariable("ConnectionStrings__DefaultConnection", connectionString);
        Environment.SetEnvironmentVariable("Jobs__Enabled", "false");
        Environment.SetEnvironmentVariable("RunMigrations", "true");
        Environment.SetEnvironmentVariable("RateLimiting__DisableIpLimits", "true");
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
    }

    public async Task ResetDatabaseAsync()
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<EpochDbContext>();
        await db.Database.ExecuteSqlRawAsync(
            "TRUNCATE users, daily_stats, hourly_stats, leaderboard_cache, aggregation_state RESTART IDENTITY CASCADE;");
    }

    public async Task WithDbAsync(Func<EpochDbContext, Task> action)
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<EpochDbContext>();
        await action(db);
    }
}
