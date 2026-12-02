using AimTracker.Services;
using Microsoft.AspNetCore.Mvc.Localization;
using OrchardCore.DisplayManagement.Notify;
using OrchardCore.Users;
using OrchardCore.Users.Events;

namespace AimTracker.Events;

/// <summary>Shows the streak and the minutes left for today right after a successful login.</summary>
public class LoginGreeting : ILoginFormEvent
{
    private readonly INotifier _notifier;
    private readonly IAimStatsService _stats;

    public LoginGreeting(INotifier notifier, IAimStatsService stats)
    {
        _notifier = notifier;
        _stats = stats;
    }

    public Task LoggingInAsync(string userName, Action<string, string> reportError) => Task.CompletedTask;

    public Task LoggingInFailedAsync(string userName) => Task.CompletedTask;

    public Task LoggingInFailedAsync(IUser user) => Task.CompletedTask;

    public Task IsLockedOutAsync(IUser user) => Task.CompletedTask;

    public async Task LoggedInAsync(IUser user)
    {
        var today = await _stats.GetTodayAsync();

        var text = today.GoalReached
            ? $"Daily goal done. Streak: {today.Streak} {(today.Streak == 1 ? "day" : "days")}."
            : $"Streak: {today.Streak} {(today.Streak == 1 ? "day" : "days")}. {today.MinutesLeft} min left to keep it today.";

        await _notifier.InformationAsync(new LocalizedHtmlString(text, text));
    }
}
