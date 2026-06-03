using Epoch.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Epoch.Tests.Integration;

/// <summary>
/// Boots the real API against a Testcontainers PostgreSQL/TimescaleDB instance.
/// Background jobs are disabled so aggregation can be triggered deterministically
/// by tests.
/// </summary>
public class EpochApiFactory(string connectionString) : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = connectionString,
                ["Jobs:Enabled"] = "false",
                ["RunMigrations"] = "true"
            });
        });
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
