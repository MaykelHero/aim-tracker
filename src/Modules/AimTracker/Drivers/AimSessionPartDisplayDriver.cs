using AimTracker.Models;
using AimTracker.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Localization;
using OrchardCore.ContentManagement.Display.ContentDisplay;
using OrchardCore.ContentManagement.Display.Models;
using OrchardCore.DisplayManagement.ModelBinding;
using OrchardCore.DisplayManagement.Views;
using OrchardCore.Modules;

namespace AimTracker.Drivers;

public class AimSessionPartDisplayDriver : ContentPartDisplayDriver<AimSessionPart>
{
    private readonly ILocalClock _clock;
    private readonly IStringLocalizer S;

    public AimSessionPartDisplayDriver(ILocalClock clock, IStringLocalizer<AimSessionPartDisplayDriver> localizer)
    {
        _clock = clock;
        S = localizer;
    }

    public override IDisplayResult Display(AimSessionPart part, BuildPartDisplayContext context) =>
        Combine(
            Initialize<AimSessionPartViewModel>("AimSessionPart", model => Populate(model, part))
                .Location("Detail", "Content:5"),
            Initialize<AimSessionPartViewModel>("AimSessionPart_Summary", model => Populate(model, part))
                .Location("Summary", "Content:5"));

    public override IDisplayResult Edit(AimSessionPart part, BuildPartEditorContext context) =>
        Initialize<AimSessionPartViewModel>(GetEditorShapeType(context), async model =>
        {
            Populate(model, part);

            // New items start on today's date in the site's time zone.
            model.PlayedOn ??= (await _clock.GetLocalNowAsync()).Date;
            if (model.Minutes == 0)
            {
                model.Minutes = 15;
            }
        });

    public override async Task<IDisplayResult> UpdateAsync(AimSessionPart part, UpdatePartEditorContext context)
    {
        var model = new AimSessionPartViewModel();

        await context.Updater.TryUpdateModelAsync(
            model, Prefix,
            m => m.Exercise, m => m.Minutes, m => m.PlayedOn,
            m => m.Score, m => m.ReactionMs, m => m.Sensitivity, m => m.VoltaicScore);

        if (!ExerciseCatalog.TryGetTechnique(model.Exercise, out var technique))
        {
            context.Updater.ModelState.AddModelError($"{Prefix}.{nameof(model.Exercise)}", S["Choose an exercise from the playlist."].Value);
        }

        var today = (await _clock.GetLocalNowAsync()).Date;
        if (model.PlayedOn.HasValue && model.PlayedOn.Value.Date > today)
        {
            context.Updater.ModelState.AddModelError($"{Prefix}.{nameof(model.PlayedOn)}", S["The date cannot be in the future."].Value);
        }

        if (context.Updater.ModelState.IsValid)
        {
            part.Exercise = model.Exercise;
            part.Technique = technique;
            part.Minutes = model.Minutes;
            part.PlayedOn = model.PlayedOn?.Date;
            part.Score = model.Score;
            part.ReactionMs = model.ReactionMs;
            part.Sensitivity = model.Sensitivity;
            part.VoltaicScore = model.VoltaicScore;
        }

        return await EditAsync(part, context);
    }

    private static void Populate(AimSessionPartViewModel model, AimSessionPart part)
    {
        model.Exercise = part.Exercise;
        model.Technique = part.Technique;
        model.Minutes = part.Minutes;
        model.PlayedOn = part.PlayedOn;
        model.Score = part.Score;
        model.ReactionMs = part.ReactionMs;
        model.Sensitivity = part.Sensitivity;
        model.VoltaicScore = part.VoltaicScore;
        model.Exercises = ExerciseCatalog.Exercises
            .Select(pair => new SelectListItem($"{pair.Key} ({pair.Value})", pair.Key, pair.Key == part.Exercise))
            .ToList();
    }
}
