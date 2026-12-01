using System.ComponentModel.DataAnnotations;
using AimTracker.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AimTracker.ViewModels;

public class AimSessionPartViewModel
{
    [Required]
    public string Exercise { get; set; } = string.Empty;

    [Range(1, 600)]
    public int Minutes { get; set; }

    [Required]
    public DateTime? PlayedOn { get; set; }

    public double? Score { get; set; }
    public int? ReactionMs { get; set; }
    public double? Sensitivity { get; set; }
    public double? VoltaicScore { get; set; }

    public Technique Technique { get; set; }

    [BindNever]
    public IList<SelectListItem> Exercises { get; set; } = new List<SelectListItem>();
}

public class TodayViewModel
{
    public TodayStats Stats { get; set; } = new();
}

public class WeekViewModel
{
    public WeekStats Stats { get; set; } = new();
}

public class ReminderBannerViewModel
{
    public TodayStats Stats { get; set; } = new();
}

public class QuickLogViewModel
{
    public TodayStats Today { get; set; } = new();
    public IList<IGrouping<Technique, string>> ExerciseGroups { get; set; } = new List<IGrouping<Technique, string>>();
    public IList<RecentSession> Recent { get; set; } = new List<RecentSession>();
}

public class RecentSession
{
    public DateTime PlayedOn { get; set; }
    public string Exercise { get; set; } = string.Empty;
    public int Minutes { get; set; }
}

public class AimSettingsViewModel
{
    [Range(1, 600)]
    public int DailyMinimumMinutes { get; set; }

    [Range(0, 3000)]
    public int WeeklyClickingTarget { get; set; }

    [Range(0, 3000)]
    public int WeeklyTrackingTarget { get; set; }

    [Range(0, 3000)]
    public int WeeklySwitchingTarget { get; set; }
}
