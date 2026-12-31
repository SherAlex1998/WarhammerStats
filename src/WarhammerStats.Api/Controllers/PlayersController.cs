using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WarhammerStats.Api.Controllers.Responses;
using WarhammerStats.Api.UseCases;

namespace WarhammerStats.Api.Controllers;

[ApiController]
[Route("api/players")]
[Authorize]
public sealed class PlayersController : ControllerBase
{
    private readonly GetPlayer _getPlayer;

    public PlayersController(GetPlayer getPlayer)
    {
        _getPlayer = getPlayer;
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<PlayerProfileResponse>> Get([FromRoute] long id, CancellationToken cancellationToken)
    {
        var player = await _getPlayer.ExecuteAsync(id, cancellationToken);
        if (player is null) return Problem(statusCode: StatusCodes.Status404NotFound, detail: $"Player {id} not found");

        return player;
    }
}
