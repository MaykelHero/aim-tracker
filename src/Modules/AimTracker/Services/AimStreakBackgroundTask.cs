using AimTracker.Models;
using Microsoft.Extensions.DependencyInjection;
using OrchardCore.BackgroundTasks;
using OrchardCore.Entities;
using OrchardCore.Settings;

namespace AimTracker.Services;

/// <summary>
/// Runs at the start of every hour and stores the current and longest streak in the site settings.
/// The writes are skipped when nothing changed, so the task is idempotent and cheap.
/// </summary>
[BackgroundTask(
    Title = "Aim streak evaluation",
    Schedule = "0 * * * *",
    Description = "Stores the current and longest practice streak.",
    LockTimeout = 3000,
    LockExpiration = 30000)]
public class AimStreakBackgroundTask : IBackgroundTask
{
    public async Task DoWorkAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        var stats = serviceProvider.GetRequiredService<IAimStatsService>();
        var siteService = serviceProvider.GetRequiredService<ISiteService>();

        var today = await stats.GetTodayAsync();

        var site = await siteService.LoadSiteSettingsAsync();
        var state = site.As<AimStreakState>();

        var longest = Math.Max(state.Longest, today.LongestStreak);

        if (state.Current == today.Streak && state.Longest == longest && state.LastEvaluated == today.Date)
        {
            return;
        }

        state.Current = today.Streak;
        state.Longest = longest;
        state.LastEvaluated = today.Date;

        site.Put(state);
        await siteService.UpdateSiteSettingsAsync(site);
    }
}
