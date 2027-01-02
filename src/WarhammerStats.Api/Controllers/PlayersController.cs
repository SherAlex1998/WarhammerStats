using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WarhammerStats.Api.Controllers.Responses.Accounts;
using WarhammerStats.Api.Controllers.Responses.Stats;
using WarhammerStats.Api.UseCases.Accounts;
using WarhammerStats.Api.UseCases.Stats;

namespace WarhammerStats.Api.Controllers;

[ApiController]
[Route("api/players")]
[Authorize]
public sealed class PlayersController : ControllerBase
{
    private readonly GetPlayer _getPlayer;
    private readonly GetPlayerOptions _getPlayerOptions;
    private readonly GetPlayerGames _getPlayerGames;
    private readonly GetPlayerStats _getPlayerStats;

    public PlayersController(
        GetPlayer getPlayer, GetPlayerOptions getPlayerOptions, GetPlayerGames getPlayerGames, GetPlayerStats getPlayerStats)
    {
        _getPlayer = getPlayer;
        _getPlayerOptions = getPlayerOptions;
        _getPlayerGames = getPlayerGames;
        _getPlayerStats = getPlayerStats;
    }

    [HttpGet]
    public async Task<ActionResult<List<PlayerOptionResponse>>> List(CancellationToken cancellationToken)
    {
        return await _getPlayerOptions.ExecuteAsync(cancellationToken);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<PlayerProfileResponse>> Get([FromRoute] long id, CancellationToken cancellationToken)
    {
        var player = await _getPlayer.ExecuteAsync(id, cancellationToken);
        if (player is null) return PlayerNotFound(id);

        return player;
    }

    [HttpGet("{id:long}/games")]
    public async Task<ActionResult<PlayedGamesResponse>> Games(
        [FromRoute] long id, CancellationToken cancellationToken, [FromQuery] int page = 1)
    {
        var games = await _getPlayerGames.ExecuteAsync(id, page, cancellationToken);
        if (games is null) return PlayerNotFound(id);

        return games;
    }

    [HttpGet("{id:long}/stats")]
    public async Task<ActionResult<PlayerStatsResponse>> Stats([FromRoute] long id, CancellationToken cancellationToken)
    {
        var stats = await _getPlayerStats.ExecuteAsync(id, cancellationToken);
        if (stats is null) return PlayerNotFound(id);

        return stats;
    }

    private ObjectResult PlayerNotFound(long id)
    {
        return Problem(statusCode: StatusCodes.Status404NotFound, detail: $"Player {id} not found");
    }
}
