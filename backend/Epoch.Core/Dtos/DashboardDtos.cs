namespace Epoch.Core.Dtos;

public record BreakdownItem(string Key, long TotalSeconds);

public record HourlySeriesPoint(DateTimeOffset Bucket, string Project, long TotalSeconds);

public record DashboardStatsResponse(
    string Range,
    long TotalSeconds,
    string? TopProject,
    string? TopLanguage,
    string? TopIde,
    IReadOnlyList<BreakdownItem> ByProject,
    IReadOnlyList<BreakdownItem> ByLanguage,
    IReadOnlyList<BreakdownItem> ByIde,
    IReadOnlyList<BreakdownItem> ByOs,
    IReadOnlyList<HourlySeriesPoint> Series);

public record LeaderboardItem(string AnonymousRank, long TotalSeconds, bool IsCurrentUser);

public record LeaderboardResponse(IReadOnlyList<LeaderboardItem> Entries);
