using Microsoft.AspNetCore.Mvc;
using WarhammerStats.Api.Auth;
using WarhammerStats.Api.Controllers.Requests.Games;
using WarhammerStats.Api.Controllers.Responses.Games;
using WarhammerStats.Api.Models.Enums;
using WarhammerStats.Api.UseCases.Games;

namespace WarhammerStats.Api.Controllers;

[ApiController]
[Route("api/games")]
[RequirePermission(Permission.Book)]
public sealed class GamesController : ControllerBase
{
    private readonly GetGames _getGames;
    private readonly GetMyGames _getMyGames;
    private readonly BookGame _bookGame;
    private readonly JoinGame _joinGame;
    private readonly CancelGame _cancelGame;

    public GamesController(
        GetGames getGames, GetMyGames getMyGames, BookGame bookGame, JoinGame joinGame, CancelGame cancelGame)
    {
        _getGames = getGames;
        _getMyGames = getMyGames;
        _bookGame = bookGame;
        _joinGame = joinGame;
        _cancelGame = cancelGame;
    }

    [HttpGet]
    public async Task<ActionResult<List<GameResponse>>> List(CancellationToken cancellationToken)
    {
        return await _getGames.ExecuteAsync(cancellationToken);
    }

    [HttpGet("mine")]
    public async Task<ActionResult<List<MyGameResponse>>> Mine(CancellationToken cancellationToken)
    {
        return await _getMyGames.ExecuteAsync(User.GetAccountId(), cancellationToken);
    }

    [HttpPost]
    public async Task<IActionResult> Book([FromBody] BookGameRequest request, CancellationToken cancellationToken)
    {
        var outcome = await _bookGame.ExecuteAsync(User.GetAccountId(), request, cancellationToken);
        return ToResult(outcome);
    }

    [HttpPost("{id:long}/join")]
    public async Task<IActionResult> Join(
        [FromRoute] long id, [FromBody] JoinGameRequest request, CancellationToken cancellationToken)
    {
        var outcome = await _joinGame.ExecuteAsync(User.GetAccountId(), id, request, cancellationToken);
        return ToResult(outcome);
    }

    [HttpPost("{id:long}/cancel")]
    public async Task<IActionResult> Cancel([FromRoute] long id, CancellationToken cancellationToken)
    {
        var canCancelAnyGame = User.HasPermission(Permission.CancelAnyGame);
        var outcome = await _cancelGame.ExecuteAsync(User.GetAccountId(), canCancelAnyGame, id, cancellationToken);
        return ToResult(outcome);
    }

    private IActionResult ToResult(BookingOutcome outcome)
    {
        switch (outcome)
        {
            case BookingOutcome.Done:
                return NoContent();
            case BookingOutcome.GameNotFound:
                return Refuse(StatusCodes.Status404NotFound, outcome);
            case BookingOutcome.NotAllowed:
                return Refuse(StatusCodes.Status403Forbidden, outcome);
            case BookingOutcome.DayIsClosed:
            case BookingOutcome.TableIsClosed:
            case BookingOutcome.TableIsTaken:
            case BookingOutcome.GameIsFull:
                return Refuse(StatusCodes.Status409Conflict, outcome);
            default:
                return Refuse(StatusCodes.Status400BadRequest, outcome);
        }
    }

    private ObjectResult Refuse(int statusCode, BookingOutcome outcome)
    {
        return Problem(statusCode: statusCode, title: outcome.ToString());
    }
}
