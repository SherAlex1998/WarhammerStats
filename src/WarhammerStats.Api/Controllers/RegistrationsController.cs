using Microsoft.AspNetCore.Mvc;
using WarhammerStats.Api.Controllers.Responses.Games;
using WarhammerStats.Api.UseCases.Games;

namespace WarhammerStats.Api.Controllers;

[ApiController]
[Route("api/registrations")]
public sealed class RegistrationsController : ControllerBase
{
    private readonly GetUpcomingRegistrations _getUpcomingRegistrations;

    public RegistrationsController(GetUpcomingRegistrations getUpcomingRegistrations)
    {
        _getUpcomingRegistrations = getUpcomingRegistrations;
    }

    [HttpGet("upcoming")]
    public async Task<ActionResult<UpcomingRegistrationsResponse>> Upcoming(CancellationToken cancellationToken)
    {
        return await _getUpcomingRegistrations.ExecuteAsync(cancellationToken);
    }
}
