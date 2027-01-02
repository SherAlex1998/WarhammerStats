using Microsoft.AspNetCore.Mvc;
using WarhammerStats.Api.Controllers.Requests.Stats;
using WarhammerStats.Api.Controllers.Responses.Stats;
using WarhammerStats.Api.UseCases.Stats;

namespace WarhammerStats.Api.Controllers;

[ApiController]
[Route("api/stats")]
public sealed class StatsController : ControllerBase
{
    private readonly GetStatsSummary _getStatsSummary;
    private readonly GetPlayedGames _getPlayedGames;

    public StatsController(GetStatsSummary getStatsSummary, GetPlayedGames getPlayedGames)
    {
        _getStatsSummary = getStatsSummary;
        _getPlayedGames = getPlayedGames;
    }

    [HttpGet("summary")]
    public async Task<ActionResult<StatsSummaryResponse>> Summary(
        [FromQuery] StatsSummaryRequest request, CancellationToken cancellationToken)
    {
        return await _getStatsSummary.ExecuteAsync(request, IsGuest(), cancellationToken);
    }

    [HttpGet("games")]
    public async Task<ActionResult<PlayedGamesResponse>> Games(
        [FromQuery] PlayedGamesRequest request, CancellationToken cancellationToken)
    {
        return await _getPlayedGames.ExecuteAsync(request, IsGuest(), cancellationToken);
    }

    private bool IsGuest()
    {
        return User.Identity?.IsAuthenticated != true;
    }
}
