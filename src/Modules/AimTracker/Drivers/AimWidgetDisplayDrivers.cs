using AimTracker.Models;
using AimTracker.Services;
using AimTracker.ViewModels;
using OrchardCore.ContentManagement.Display.ContentDisplay;
using OrchardCore.ContentManagement.Display.Models;
using OrchardCore.DisplayManagement.Views;

namespace AimTracker.Drivers;

/// <summary>Display driver of the "today" widget: loads the numbers for the shape.</summary>
public class AimTodayPartDisplayDriver : ContentPartDisplayDriver<AimTodayPart>
{
    private readonly IAimStatsService _stats;

    public AimTodayPartDisplayDriver(IAimStatsService stats)
    {
        _stats = stats;
    }

    public override IDisplayResult Display(AimTodayPart part, BuildPartDisplayContext context) =>
        Initialize<TodayViewModel>("AimTodayPart", async model => model.Stats = await _stats.GetTodayAsync())
            .Location("Detail", "Content:5");
}

/// <summary>Display driver of the "this week" widget.</summary>
public class AimWeekPartDisplayDriver : ContentPartDisplayDriver<AimWeekPart>
{
    private readonly IAimStatsService _stats;

    public AimWeekPartDisplayDriver(IAimStatsService stats)
    {
        _stats = stats;
    }

    public override IDisplayResult Display(AimWeekPart part, BuildPartDisplayContext context) =>
        Initialize<WeekViewModel>("AimWeekPart", async model => model.Stats = await _stats.GetWeekAsync(0))
            .Location("Detail", "Content:5");
}
