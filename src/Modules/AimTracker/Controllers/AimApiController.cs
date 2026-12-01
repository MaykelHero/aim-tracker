using AimTracker.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrchardCore.Security.Permissions;

namespace AimTracker.Controllers;

/// <summary>Small JSON API, for example for a stream overlay or a phone shortcut.</summary>
[ApiController]
[Route("api/aim")]
public class AimApiController : ControllerBase
{
    private readonly IAimStatsService _stats;
    private readonly IAuthorizationService _authorizationService;

    public AimApiController(IAimStatsService stats, IAuthorizationService authorizationService)
    {
        _stats = stats;
        _authorizationService = authorizationService;
    }

    [HttpGet("today")]
    public async Task<IActionResult> Today()
    {
        if (!await _authorizationService.AuthorizeAsync(User, AimPermissions.ManageAimTraining))
        {
            return Unauthorized();
        }

        return Ok(await _stats.GetTodayAsync());
    }

    [HttpGet("week")]
    public async Task<IActionResult> Week([FromQuery] int offset = 0)
    {
        if (!await _authorizationService.AuthorizeAsync(User, AimPermissions.ManageAimTraining))
        {
            return Unauthorized();
        }

        return Ok(await _stats.GetWeekAsync(Math.Min(0, Math.Max(-52, offset))));
    }
}
