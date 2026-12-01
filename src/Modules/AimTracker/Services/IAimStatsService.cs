using AimTracker.Models;
using AimTracker.ViewModels;

namespace AimTracker.Services;

public interface IAimStatsService
{
    Task<DateTime> GetLocalTodayAsync();

    Task<TodayStats> GetTodayAsync();

    Task<WeekStats> GetWeekAsync(int weekOffset = 0);

    Task<IList<RecentSession>> GetRecentAsync(int count);
}

/// <summary>
/// Singleton counter that is part of every cache key. Bumping it makes all cached stats of the
/// tenant stale at once, which is how publishing a session invalidates the cache.
/// </summary>
public class AimCacheVersion
{
    private int _version;

    public int Current => _version;

    public void Bump() => Interlocked.Increment(ref _version);
}
