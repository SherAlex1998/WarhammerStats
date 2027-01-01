using Microsoft.AspNetCore.Mvc;
using WarhammerStats.Api.Controllers.Responses.Club;
using WarhammerStats.Api.UseCases.Club;

namespace WarhammerStats.Api.Controllers;

[ApiController]
[Route("api/systems")]
public sealed class SystemsController : ControllerBase
{
    private readonly GetSystems _getSystems;

    public SystemsController(GetSystems getSystems)
    {
        _getSystems = getSystems;
    }

    [HttpGet]
    public async Task<ActionResult<List<SystemResponse>>> List(CancellationToken cancellationToken)
    {
        return await _getSystems.ExecuteAsync(cancellationToken);
    }
}
