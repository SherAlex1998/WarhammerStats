using Microsoft.AspNetCore.Mvc;
using WarhammerStats.Api.Controllers.Responses;
using WarhammerStats.Api.UseCases;

namespace WarhammerStats.Api.Controllers;

[ApiController]
[Route("api/game-days")]
public sealed class GameDaysController : ControllerBase
{
    private readonly GetGameDays _getGameDays;

    public GameDaysController(GetGameDays getGameDays)
    {
        _getGameDays = getGameDays;
    }

    [HttpGet]
    public async Task<ActionResult<List<GameDayResponse>>> List(CancellationToken cancellationToken)
    {
        return await _getGameDays.ExecuteAsync(cancellationToken);
    }
}
