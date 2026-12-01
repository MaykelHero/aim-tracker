using AimTracker.Services;
using AimTracker.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using OrchardCore.Admin;
using OrchardCore.DisplayManagement;
using OrchardCore.DisplayManagement.Layout;
using OrchardCore.DisplayManagement.Shapes;
using OrchardCore.Security.Permissions;

namespace AimTracker.Filters;

/// <summary>
/// Result filter that adds a reminder banner to the top of the content zone of front end pages
/// as long as the signed in user has not reached the daily minimum.
/// </summary>
public class ShapeInjectionFilter : IAsyncResultFilter
{
    private readonly ILayoutAccessor _layoutAccessor;
    private readonly IShapeFactory _shapeFactory;
    private readonly IAimStatsService _stats;
    private readonly IAuthorizationService _authorizationService;

    public ShapeInjectionFilter(
        ILayoutAccessor layoutAccessor,
        IShapeFactory shapeFactory,
        IAimStatsService stats,
        IAuthorizationService authorizationService)
    {
        _layoutAccessor = layoutAccessor;
        _shapeFactory = shapeFactory;
        _stats = stats;
        _authorizationService = authorizationService;
    }

    public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
    {
        var request = context.HttpContext.Request;
        var isAjax = string.Equals(request.Headers["X-Requested-With"], "XMLHttpRequest", StringComparison.OrdinalIgnoreCase);

        if (!isAjax
            && context.Result is ViewResult
            && !AdminAttribute.IsApplied(context.HttpContext)
            && context.HttpContext.User.Identity?.IsAuthenticated == true
            && await _authorizationService.AuthorizeAsync(context.HttpContext.User, AimPermissions.ManageAimTraining))
        {
            var today = await _stats.GetTodayAsync();

            if (!today.GoalReached)
            {
                var banner = await _shapeFactory.CreateAsync<ReminderBannerViewModel>(
                    "AimReminderBanner",
                    model =>
                    {
                        model.Stats = today;
                        return ValueTask.CompletedTask;
                    });

                var layout = await _layoutAccessor.GetLayoutAsync();
                var zone = layout.Zones["Content"];
                await zone.AddAsync(banner, "-10");
            }
        }

        await next();
    }
}
