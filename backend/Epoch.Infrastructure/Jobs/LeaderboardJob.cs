using Epoch.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Epoch.Infrastructure.Jobs;

public class LeaderboardJob(IServiceScopeFactory scopeFactory, ILogger<LeaderboardJob> logger) : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(60);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Interval);

        do
        {
            try
            {
                using var scope = scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<EpochDbContext>();
                var clock = scope.ServiceProvider.GetRequiredService<TimeProvider>();
                await LeaderboardRunner.RunOnceAsync(db, clock, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Leaderboard job failed");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}
