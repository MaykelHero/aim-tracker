using AimTracker.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using OrchardCore.DisplayManagement.Entities;
using OrchardCore.DisplayManagement.Handlers;
using OrchardCore.DisplayManagement.Views;
using OrchardCore.Security.Permissions;
using OrchardCore.Settings;

namespace AimTracker.Settings;

/// <summary>Editor for the practice goals, shown as its own group in the Settings menu.</summary>
public class AimSettingsDisplayDriver : SiteDisplayDriver<AimSettings>
{
    public const string GroupId = "aimtracker";

    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IAuthorizationService _authorizationService;

    public AimSettingsDisplayDriver(
        IHttpContextAccessor httpContextAccessor,
        IAuthorizationService authorizationService)
    {
        _httpContextAccessor = httpContextAccessor;
        _authorizationService = authorizationService;
    }

    protected override string SettingsGroupId => GroupId;

    public override async Task<IDisplayResult?> EditAsync(ISite site, AimSettings settings, BuildEditorContext context)
    {
        if (!await IsAuthorizedAsync())
        {
            return null;
        }

        return Initialize<AimSettingsViewModel>("AimSettings_Edit", model =>
        {
            model.DailyMinimumMinutes = settings.DailyMinimumMinutes;
            model.WeeklyClickingTarget = settings.WeeklyClickingTarget;
            model.WeeklyTrackingTarget = settings.WeeklyTrackingTarget;
            model.WeeklySwitchingTarget = settings.WeeklySwitchingTarget;
        }).Location("Content:5").OnGroup(GroupId);
    }

    public override async Task<IDisplayResult?> UpdateAsync(ISite site, AimSettings settings, UpdateEditorContext context)
    {
        if (context.GroupId == GroupId && await IsAuthorizedAsync())
        {
            var model = new AimSettingsViewModel();
            await context.Updater.TryUpdateModelAsync(model, Prefix);

            if (context.Updater.ModelState.IsValid)
            {
                settings.DailyMinimumMinutes = model.DailyMinimumMinutes;
                settings.WeeklyClickingTarget = model.WeeklyClickingTarget;
                settings.WeeklyTrackingTarget = model.WeeklyTrackingTarget;
                settings.WeeklySwitchingTarget = model.WeeklySwitchingTarget;
            }
        }

        return await EditAsync(site, settings, context);
    }

    private async Task<bool> IsAuthorizedAsync()
    {
        var user = _httpContextAccessor.HttpContext?.User;
        return user != null && await _authorizationService.AuthorizeAsync(user, AimPermissions.ManageAimTraining);
    }
}
