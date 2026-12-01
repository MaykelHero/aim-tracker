using OrchardCore.ContentManagement;

namespace AimTracker.Models;

/// <summary>
/// One practice entry: how long you trained an exercise on a given day. Orchard stores the
/// public properties of a part as JSON inside the content item.
/// </summary>
public class AimSessionPart : ContentPart
{
    public string Exercise { get; set; } = string.Empty;

    public Technique Technique { get; set; }

    public int Minutes { get; set; }

    /// <summary>Local date (in the site's time zone) the session belongs to. Nullable so it can be indexed.</summary>
    public DateTime? PlayedOn { get; set; }

    public double? Score { get; set; }

    public int? ReactionMs { get; set; }

    public double? Sensitivity { get; set; }

    /// <summary>Optional: your Voltaic benchmark score when you benchmarked that day.</summary>
    public double? VoltaicScore { get; set; }

    public static string BuildDisplayText(string exercise, int minutes, DateTime? playedOn) =>
        $"{exercise}, {minutes} min ({playedOn:yyyy-MM-dd})";
}

/// <summary>Marker part for the "today" widget. It has no data, its driver calculates the numbers.</summary>
public class AimTodayPart : ContentPart
{
}

/// <summary>Marker part for the "this week" widget.</summary>
public class AimWeekPart : ContentPart
{
}
