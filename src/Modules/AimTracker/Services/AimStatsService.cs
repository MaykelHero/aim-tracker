using AimTracker.Indexes;
using AimTracker.Models;
using AimTracker.Settings;
using AimTracker.ViewModels;
using Microsoft.Extensions.Caching.Memory;
using OrchardCore.Entities;
using OrchardCore.Modules;
using OrchardCore.Settings;
using YesSql;

namespace AimTracker.Services;

/// <summary>
/// Calculates today's progress, streaks and the weekly recap from the SQL index table.
/// Results are cached for a few minutes and invalidated when a session is published.
/// </summary>
public class AimStatsService : IAimStatsService
{
    private static readonly TimeSpan CacheTime = TimeSpan.FromMinutes(5);

    private readonly ISession _session;
    private readonly ISiteService _siteService;
    private readonly ILocalClock _localClock;
    private readonly IMemoryCache _cache;
    private readonly AimCacheVersion _version;

    public AimStatsService(
        ISession session,
        ISiteService siteService,
        ILocalClock localClock,
        IMemoryCache cache,
        AimCacheVersion version)
    {
        _session = session;
        _siteService = siteService;
        _localClock = localClock;
        _cache = cache;
        _version = version;
    }

    public async Task<DateTime> GetLocalTodayAsync() => (await _localClock.GetLocalNowAsync()).Date;

    public async Task<TodayStats> GetTodayAsync()
    {
        var today = await GetLocalTodayAsync();
        var key = $"aim:today:{_version.Current}:{today:yyyyMMdd}";

        if (_cache.TryGetValue(key, out TodayStats? cached) && cached != null)
        {
            return cached;
        }

        var settings = await _siteService.GetSettingsAsync<AimSettings>();
        var rows = (await _session.QueryIndex<AimSessionPartIndex>(x => x.PlayedOn >= today.AddDays(-400)).ListAsync()).ToList();

        var minutesByDay = rows
            .GroupBy(x => x.PlayedOn.Date)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Minutes));

        var (current, longest) = CalculateStreaks(minutesByDay, today, settings.DailyMinimumMinutes);

        var siteSettings = await _siteService.GetSiteSettingsAsync();
        var saved = siteSettings.As<AimStreakState>();

        var stats = new TodayStats
        {
            Date = today,
            Minutes = minutesByDay.TryGetValue(today, out var minutes) ? minutes : 0,
            DailyMinimum = settings.DailyMinimumMinutes,
            Streak = current,
            LongestStreak = Math.Max(longest, saved.Longest),
        };

        _cache.Set(key, stats, CacheTime);
        return stats;
    }

    public async Task<WeekStats> GetWeekAsync(int weekOffset = 0)
    {
        var today = await GetLocalTodayAsync();
        var key = $"aim:week:{_version.Current}:{today:yyyyMMdd}:{weekOffset}";

        if (_cache.TryGetValue(key, out WeekStats? cached) && cached != null)
        {
            return cached;
        }

        var settings = await _siteService.GetSettingsAsync<AimSettings>();

        var weekStart = StartOfWeek(today).AddDays(7 * weekOffset);
        var weekEnd = weekStart.AddDays(6);

        var rows = (await _session
            .QueryIndex<AimSessionPartIndex>(x => x.PlayedOn >= weekStart && x.PlayedOn <= weekEnd)
            .ListAsync()).ToList();

        var perExercise = rows
            .GroupBy(x => x.Exercise)
            .Select(g => new ExerciseMinutes
            {
                Exercise = g.Key,
                Technique = ExerciseCatalog.TryGetTechnique(g.Key, out var t) ? t : Technique.Clicking,
                Minutes = g.Sum(x => x.Minutes),
            })
            .OrderByDescending(x => x.Minutes)
            .ToList();

        var targets = new Dictionary<Technique, int>
        {
            [Technique.Clicking] = settings.WeeklyClickingTarget,
            [Technique.Tracking] = settings.WeeklyTrackingTarget,
            [Technique.Switching] = settings.WeeklySwitchingTarget,
        };

        var stats = new WeekStats
        {
            WeekStart = weekStart,
            WeekEnd = weekEnd,
            WeekOffset = weekOffset,
            DaysLeft = weekOffset == 0 ? Math.Max(0, (weekEnd - today).Days + 1) : 0,
            TotalMinutes = rows.Sum(x => x.Minutes),
            Exercises = perExercise,
            MostPracticed = perExercise.FirstOrDefault()?.Exercise,
            Techniques = targets.Select(pair => new TechniqueProgress
            {
                Technique = pair.Key,
                Target = pair.Value,
                Minutes = perExercise.Where(e => e.Technique == pair.Key).Sum(e => e.Minutes),
            }).ToList(),
            NotPracticed = ExerciseCatalog.Exercises.Keys
                .Where(name => perExercise.All(e => e.Exercise != name))
                .ToList(),
        };

        stats.VoltaicScore = LatestVoltaic(rows);

        var previousStart = weekStart.AddDays(-7);
        var previousRows = await _session
            .QueryIndex<AimSessionPartIndex>(x => x.PlayedOn >= previousStart && x.PlayedOn < weekStart)
            .ListAsync();
        stats.PreviousVoltaicScore = LatestVoltaic(previousRows);

        _cache.Set(key, stats, CacheTime);
        return stats;
    }

    public async Task<IList<RecentSession>> GetRecentAsync(int count)
    {
        var rows = await _session
            .QueryIndex<AimSessionPartIndex>()
            .OrderByDescending(x => x.PlayedOn)
            .Take(count)
            .ListAsync();

        return rows
            .Select(x => new RecentSession { PlayedOn = x.PlayedOn, Exercise = x.Exercise, Minutes = x.Minutes })
            .ToList();
    }

    private static double? LatestVoltaic(IEnumerable<AimSessionPartIndex> rows) =>
        rows.Where(x => x.VoltaicScore != null)
            .OrderByDescending(x => x.PlayedOn)
            .Select(x => x.VoltaicScore)
            .FirstOrDefault();

    /// <summary>Weeks run Monday to Sunday.</summary>
    public static DateTime StartOfWeek(DateTime date)
    {
        var diff = ((int)date.DayOfWeek + 6) % 7;
        return date.Date.AddDays(-diff);
    }

    /// <summary>
    /// A day counts when its minutes reach the daily minimum. The current streak ends today, or
    /// yesterday when today is still open, so it does not break before the day is over.
    /// </summary>
    public static (int Current, int Longest) CalculateStreaks(
        IReadOnlyDictionary<DateTime, int> minutesByDay, DateTime today, int dailyMinimum)
    {
        bool Qualifies(DateTime day) => minutesByDay.TryGetValue(day, out var m) && m >= dailyMinimum;

        var cursor = Qualifies(today) ? today : today.AddDays(-1);
        var current = 0;
        while (Qualifies(cursor))
        {
            current++;
            cursor = cursor.AddDays(-1);
        }

        var longest = 0;
        var run = 0;
        foreach (var day in minutesByDay.Keys.OrderBy(d => d))
        {
            if (!Qualifies(day))
            {
                run = 0;
                continue;
            }

            run = Qualifies(day.AddDays(-1)) ? run + 1 : 1;
            longest = Math.Max(longest, run);
        }

        return (current, Math.Max(longest, current));
    }
}
