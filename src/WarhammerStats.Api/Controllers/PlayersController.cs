using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WarhammerStats.Api.Controllers.Responses;
using WarhammerStats.Api.UseCases.Accounts;

namespace WarhammerStats.Api.Controllers;

[ApiController]
[Route("api/players")]
[Authorize]
public sealed class PlayersController : ControllerBase
{
    private readonly GetPlayer _getPlayer;
    private readonly GetPlayerOptions _getPlayerOptions;

    public PlayersController(GetPlayer getPlayer, GetPlayerOptions getPlayerOptions)
    {
        _getPlayer = getPlayer;
        _getPlayerOptions = getPlayerOptions;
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
        if (player is null) return Problem(statusCode: StatusCodes.Status404NotFound, detail: $"Player {id} not found");

        return player;
    }
}
