using Epoch.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Epoch.Infrastructure.Jobs;

public class AggregationJob(IServiceScopeFactory scopeFactory, ILogger<AggregationJob> logger) : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(15);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Interval);

        // Run once immediately on startup, then on every tick.
        do
        {
            try
            {
                using var scope = scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<EpochDbContext>();
                int processed;
                do
                {
                    processed = await AggregationRunner.RunOnceAsync(db, stoppingToken);
                }
                while (processed == AggregationRunner.BatchSize);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Aggregation job failed");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}
