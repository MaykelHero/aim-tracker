namespace AimTracker.Models;

/// <summary>
/// The scenarios of the playlist (Voltaic Season 3 Novice) grouped by aiming technique.
/// Keeping them in one place makes the editor dropdown, the validation and the weekly recap agree.
/// </summary>
public static class ExerciseCatalog
{
    public static readonly IReadOnlyDictionary<string, Technique> Exercises = new Dictionary<string, Technique>
    {
        ["Angleshot"] = Technique.Clicking,
        ["Popshot"] = Technique.Clicking,
        ["Quadshot"] = Technique.Clicking,
        ["Wideshot"] = Technique.Clicking,
        ["Frogshot"] = Technique.Clicking,
        ["Floatshot"] = Technique.Clicking,
        ["Shifttrack"] = Technique.Tracking,
        ["Jettrack"] = Technique.Tracking,
        ["Quaketrack"] = Technique.Tracking,
        ["Controltrack"] = Technique.Tracking,
        ["Steadytrack"] = Technique.Tracking,
        ["Pokeswitch"] = Technique.Switching,
        ["Temposwitch"] = Technique.Switching,
        ["Boltswitch"] = Technique.Switching,
        ["Dartswitch"] = Technique.Switching,
        ["Smoothswitch"] = Technique.Switching,
        ["Leapswitch"] = Technique.Switching,
    };

    public static bool TryGetTechnique(string? exercise, out Technique technique)
    {
        technique = default;
        return exercise != null && Exercises.TryGetValue(exercise, out technique);
    }
}
