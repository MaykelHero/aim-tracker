using AimTracker.Drivers;
using AimTracker.Events;
using AimTracker.Filters;
using AimTracker.Handlers;
using AimTracker.Indexes;
using AimTracker.Models;
using AimTracker.Services;
using AimTracker.Settings;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using OrchardCore.BackgroundTasks;
using OrchardCore.ContentManagement;
using OrchardCore.ContentManagement.Display.ContentDisplay;
using OrchardCore.Data;
using OrchardCore.Data.Migration;
using OrchardCore.DisplayManagement.Handlers;
using OrchardCore.Modules;
using OrchardCore.Navigation;
using OrchardCore.Security.Permissions;
using OrchardCore.Settings;
using OrchardCore.Users.Events;

namespace AimTracker;

public class Startup : StartupBase
{
    public override void ConfigureServices(IServiceCollection services)
    {
        // Parts with their display drivers and handler
        services.AddContentPart<AimSessionPart>()
            .UseDisplayDriver<AimSessionPartDisplayDriver>()
            .AddHandler<AimSessionPartHandler>();
        services.AddContentPart<AimTodayPart>().UseDisplayDriver<AimTodayPartDisplayDriver>();
        services.AddContentPart<AimWeekPart>().UseDisplayDriver<AimWeekPartDisplayDriver>();

        // Database: index provider and migrations
        services.AddIndexProvider<AimSessionPartIndexProvider>();
        services.AddDataMigration<Migrations>();

        // Admin: permission, menu, settings
        services.AddPermissionProvider<AimPermissions>();
        services.AddNavigationProvider<AdminMenu>();
        services.AddSiteDisplayDriver<AimSettingsDisplayDriver>();

        // Services
        services.AddSingleton<AimCacheVersion>();
        services.AddScoped<IAimStatsService, AimStatsService>();

        // Background task, login event, layout filter
        services.AddSingleton<IBackgroundTask, AimStreakBackgroundTask>();
        services.AddScoped<ILoginFormEvent, LoginGreeting>();
        services.Configure<MvcOptions>(options => options.Filters.Add(typeof(ShapeInjectionFilter)));
    }
}
