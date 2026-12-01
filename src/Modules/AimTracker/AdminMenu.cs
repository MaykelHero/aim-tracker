using AimTracker.Settings;
using Microsoft.Extensions.Localization;
using OrchardCore.Navigation;

namespace AimTracker;

/// <summary>Adds an "Aim Tracker" entry with quick links to the admin menu.</summary>
public class AdminMenu : AdminNavigationProvider
{
    private readonly IStringLocalizer S;

    public AdminMenu(IStringLocalizer<AdminMenu> localizer)
    {
        S = localizer;
    }

    protected override ValueTask BuildAsync(NavigationBuilder builder)
    {
        builder
            .Add(S["Aim Tracker"], "5", tracker => tracker
                .AddClass("aimtracker").Id("aimtracker")
                .Add(S["Quick log"], "1", item => item
                    .Url("~/aim/log")
                    .Permission(AimPermissions.ManageAimTraining)
                    .LocalNav())
                .Add(S["Weekly recap"], "2", item => item
                    .Url("~/aim/recap")
                    .Permission(AimPermissions.ManageAimTraining)
                    .LocalNav())
                .Add(S["Settings"], "3", item => item
                    .Action("Index", "Admin", new
                    {
                        area = "OrchardCore.Settings",
                        groupId = AimSettingsDisplayDriver.GroupId,
                    })
                    .Permission(AimPermissions.ManageAimTraining)
                    .LocalNav()));

        return ValueTask.CompletedTask;
    }
}
