using Microsoft.AspNetCore.Mvc;
using WarhammerStats.Api.Auth;
using WarhammerStats.Api.Controllers.Requests.Club;
using WarhammerStats.Api.Controllers.Responses.Club;
using WarhammerStats.Api.Models.Enums;
using WarhammerStats.Api.UseCases.Club;

namespace WarhammerStats.Api.Controllers;

[ApiController]
[Route("api/game-days")]
public sealed class GameDaysController : ControllerBase
{
    private readonly GetGameDays _getGameDays;
    private readonly GetGameDaysForAdmin _getGameDaysForAdmin;
    private readonly AddGameDay _addGameDay;
    private readonly UpdateGameDay _updateGameDay;

    public GameDaysController(
        GetGameDays getGameDays,
        GetGameDaysForAdmin getGameDaysForAdmin,
        AddGameDay addGameDay,
        UpdateGameDay updateGameDay)
    {
        _getGameDays = getGameDays;
        _getGameDaysForAdmin = getGameDaysForAdmin;
        _addGameDay = addGameDay;
        _updateGameDay = updateGameDay;
    }

    [HttpGet]
    public async Task<ActionResult<List<GameDayResponse>>> List(CancellationToken cancellationToken)
    {
        return await _getGameDays.ExecuteAsync(cancellationToken);
    }

    [HttpGet("all")]
    [RequirePermission(Permission.ManageGameDays)]
    public async Task<ActionResult<List<AdminGameDayResponse>>> ListAll(CancellationToken cancellationToken)
    {
        return await _getGameDaysForAdmin.ExecuteAsync(cancellationToken);
    }

    [HttpPost]
    [RequirePermission(Permission.ManageGameDays)]
    public async Task<IActionResult> Add([FromBody] AddGameDayRequest request, CancellationToken cancellationToken)
    {
        var outcome = await _addGameDay.ExecuteAsync(request.Date, cancellationToken);
        return ToResult(outcome);
    }

    [HttpPut("{date}")]
    [RequirePermission(Permission.ManageGameDays)]
    public async Task<IActionResult> Update(
        [FromRoute] DateOnly date, [FromBody] UpdateGameDayRequest request, CancellationToken cancellationToken)
    {
        var outcome = await _updateGameDay.ExecuteAsync(date, request, cancellationToken);
        return ToResult(outcome);
    }

    private IActionResult ToResult(SaveGameDayOutcome outcome)
    {
        switch (outcome)
        {
            case SaveGameDayOutcome.Done:
                return NoContent();
            case SaveGameDayOutcome.DayNotFound:
                return Problem(statusCode: StatusCodes.Status404NotFound, title: outcome.ToString());
            default:
                return Problem(statusCode: StatusCodes.Status409Conflict, title: outcome.ToString());
        }
    }
}
