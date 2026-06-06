namespace Epoch.Core.Common;

/// <summary>
/// Resolves user-supplied IANA timezone identifiers to <see cref="TimeZoneInfo"/>.
/// .NET accepts both IANA and Windows ids across platforms, so the same stored
/// value (e.g. "Europe/Berlin") works on Linux and Windows. Unknown values fall
/// back to UTC so a bad stored value never breaks aggregation or the dashboard.
/// </summary>
public static class TimeZones
{
    public static bool IsValid(string id) =>
        TimeZoneInfo.TryFindSystemTimeZoneById(id, out _);

    public static TimeZoneInfo Resolve(string? id) =>
        id is not null && TimeZoneInfo.TryFindSystemTimeZoneById(id, out var tz)
            ? tz
            : TimeZoneInfo.Utc;
}
