namespace AimTracker.Models;

public class TodayStats
{
    public DateTime Date { get; set; }
    public int Minutes { get; set; }
    public int DailyMinimum { get; set; }
    public int MinutesLeft => Math.Max(0, DailyMinimum - Minutes);
    public bool GoalReached => Minutes >= DailyMinimum;
    public int Streak { get; set; }
    public int LongestStreak { get; set; }
}

public class TechniqueProgress
{
    public Technique Technique { get; set; }
    public int Minutes { get; set; }
    public int Target { get; set; }
    public int Remaining => Math.Max(0, Target - Minutes);
    public int Percent => Target <= 0 ? 100 : Math.Min(100, (int)Math.Round(Minutes * 100.0 / Target));
    public bool Done => Minutes >= Target;
}

public class ExerciseMinutes
{
    public string Exercise { get; set; } = string.Empty;
    public Technique Technique { get; set; }
    public int Minutes { get; set; }
}

public class WeekStats
{
    public DateTime WeekStart { get; set; }
    public DateTime WeekEnd { get; set; }
    public int WeekOffset { get; set; }
    public bool IsCurrentWeek => WeekOffset == 0;
    public int DaysLeft { get; set; }
    public int TotalMinutes { get; set; }
    public List<TechniqueProgress> Techniques { get; set; } = new();
    public List<ExerciseMinutes> Exercises { get; set; } = new();
    public List<string> NotPracticed { get; set; } = new();
    public string? MostPracticed { get; set; }
    public double? VoltaicScore { get; set; }
    public double? PreviousVoltaicScore { get; set; }
}

/// <summary>State of the streak, updated every night by the background task and stored in the site settings.</summary>
public class AimStreakState
{
    public int Current { get; set; }
    public int Longest { get; set; }
    public DateTime? LastEvaluated { get; set; }
}
