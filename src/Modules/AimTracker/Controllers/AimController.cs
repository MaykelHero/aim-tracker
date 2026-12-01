using System.Security.Claims;
using AimTracker.Models;
using AimTracker.Services;
using AimTracker.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Localization;
using OrchardCore.ContentManagement;
using OrchardCore.DisplayManagement.Notify;
using OrchardCore.Security.Permissions;

namespace AimTracker.Controllers;

/// <summary>Front end pages: one tap quick log and the weekly recap.</summary>
public class AimController : Controller
{
    private readonly IContentManager _contentManager;
    private readonly IAimStatsService _stats;
    private readonly IAuthorizationService _authorizationService;
    private readonly INotifier _notifier;

    public AimController(
        IContentManager contentManager,
        IAimStatsService stats,
        IAuthorizationService authorizationService,
        INotifier notifier)
    {
        _contentManager = contentManager;
        _stats = stats;
        _authorizationService = authorizationService;
        _notifier = notifier;
    }

    [HttpGet("aim/log")]
    public async Task<IActionResult> Index()
    {
        if (await DeniedAsync() is { } denied)
        {
            return denied;
        }

        var model = new QuickLogViewModel
        {
            Today = await _stats.GetTodayAsync(),
            Recent = await _stats.GetRecentAsync(8),
            ExerciseGroups = ExerciseCatalog.Exercises
                .GroupBy(pair => pair.Value, pair => pair.Key)
                .ToList(),
        };

        return View(model);
    }

    [HttpPost("aim/log")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Log(string exercise, int minutes, double? voltaicScore)
    {
        if (await DeniedAsync() is { } denied)
        {
            return denied;
        }

        if (!ExerciseCatalog.TryGetTechnique(exercise, out var technique) || minutes < 1 || minutes > 600)
        {
            await _notifier.ErrorAsync(new LocalizedHtmlString("Invalid log", "Pick an exercise and 1 to 600 minutes."));
            return RedirectToAction(nameof(Index));
        }

        var today = await _stats.GetLocalTodayAsync();
        await CreateSessionAsync(exercise, technique, minutes, today, voltaicScore);

        var stats = await _stats.GetTodayAsync();
        var message = $"Logged {minutes} min of {exercise}. Today: {stats.Minutes}/{stats.DailyMinimum} min.";
        await _notifier.SuccessAsync(new LocalizedHtmlString(message, message));

        return RedirectToAction(nameof(Index));
    }

    [HttpGet("aim/recap")]
    public async Task<IActionResult> Recap(int week = 0)
    {
        if (await DeniedAsync() is { } denied)
        {
            return denied;
        }

        // Only the current week and the past can be looked at.
        week = Math.Min(0, Math.Max(-52, week));
        return View(await _stats.GetWeekAsync(week));
    }

    /// <summary>Creates a few days of random sessions, handy to show the recap in a demo.</summary>
    [HttpPost("aim/demo")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Demo()
    {
        if (await DeniedAsync() is { } denied)
        {
            return denied;
        }

        var random = new Random(42);
        var names = ExerciseCatalog.Exercises.Keys.ToList();
        var today = await _stats.GetLocalTodayAsync();

        for (var daysAgo = 1; daysAgo <= 10; daysAgo++)
        {
            for (var i = 0; i < 3; i++)
            {
                var exercise = names[random.Next(names.Count)];
                ExerciseCatalog.TryGetTechnique(exercise, out var technique);
                var voltaic = daysAgo % 7 == 0 && i == 0 ? 400 + random.Next(0, 120) : (double?)null;
                await CreateSessionAsync(exercise, technique, random.Next(5, 25), today.AddDays(-daysAgo), voltaic);
            }
        }

        await _notifier.SuccessAsync(new LocalizedHtmlString("Demo", "Added demo sessions for the last 10 days."));
        return RedirectToAction(nameof(Recap));
    }

    private async Task CreateSessionAsync(string exercise, Technique technique, int minutes, DateTime day, double? voltaic)
    {
        var item = await _contentManager.NewAsync("TrainingSession");
        item.Owner = User.FindFirstValue(ClaimTypes.NameIdentifier);
        item.Author = User.Identity?.Name;
        item.DisplayText = AimSessionPart.BuildDisplayText(exercise, minutes, day);

        item.Alter<AimSessionPart>(part =>
        {
            part.Exercise = exercise;
            part.Technique = technique;
            part.Minutes = minutes;
            part.PlayedOn = day.Date;
            part.VoltaicScore = voltaic;
        });

        await _contentManager.CreateAsync(item, VersionOptions.Published);
    }

    private async Task<IActionResult?> DeniedAsync()
    {
        if (await _authorizationService.AuthorizeAsync(User, AimPermissions.ManageAimTraining))
        {
            return null;
        }

        return User.Identity?.IsAuthenticated == true ? Forbid() : Challenge();
    }
}
