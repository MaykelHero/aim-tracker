namespace AimTracker.Settings;

/// <summary>Practice goals, editable under Settings > Aim Tracker. Stored as JSON in the site settings.</summary>
public class AimSettings
{
    public int DailyMinimumMinutes { get; set; } = 30;
    public int WeeklyClickingTarget { get; set; } = 120;
    public int WeeklyTrackingTarget { get; set; } = 120;
    public int WeeklySwitchingTarget { get; set; } = 90;
}
