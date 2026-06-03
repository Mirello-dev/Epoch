namespace Epoch.Core.Entities;

/// <summary>
/// Singleton row tracking how far the aggregation job has processed, so each
/// run only scans heartbeats newer than the last watermark.
/// </summary>
public class AggregationState
{
    public int Id { get; set; }
    public DateTimeOffset LastProcessedTimestamp { get; set; }
}
