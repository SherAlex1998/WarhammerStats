using Microsoft.AspNetCore.Mvc;
using WarhammerStats.Api.Controllers.Responses.Club;
using WarhammerStats.Api.UseCases.Club;

namespace WarhammerStats.Api.Controllers;

[ApiController]
[Route("api/factions")]
public sealed class FactionsController : ControllerBase
{
    private readonly GetFactions _getFactions;

    public FactionsController(GetFactions getFactions)
    {
        _getFactions = getFactions;
    }

    [HttpGet]
    public async Task<ActionResult<List<FactionResponse>>> List(CancellationToken cancellationToken)
    {
        return await _getFactions.ExecuteAsync(cancellationToken);
    }
}
