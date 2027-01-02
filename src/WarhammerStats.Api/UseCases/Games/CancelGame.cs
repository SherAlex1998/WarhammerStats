using WarhammerStats.Api.Models.Enums;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Api.Services;

namespace WarhammerStats.Api.UseCases.Games;

public sealed class CancelGame
{
    private readonly GameRepository _games;
    private readonly GameAnnouncer _announcer;
    private readonly ILogger<CancelGame> _logger;

    public CancelGame(GameRepository games, GameAnnouncer announcer, ILogger<CancelGame> logger)
    {
        _games = games;
        _announcer = announcer;
        _logger = logger;
    }

    public async Task<BookingOutcome> ExecuteAsync(
        long accountId, bool canCancelAnyGame, long gameId, CancellationToken cancellationToken)
    {
        var game = await _games.FindActiveAsync(gameId, ClubCalendar.GetToday(), cancellationToken);
        if (game is null) return BookingOutcome.GameNotFound;

        var players = await _games.GetPlayersAsync([gameId], cancellationToken);
        var isHost = players.Any(player => player.AccountId == accountId && player.Side == 1);
        var isOpponent = players.Any(player => player.AccountId == accountId && player.Side == 2);
        if (isOpponent)
        {
            await _games.RemoveOpponentsAsync(gameId, cancellationToken);
            _logger.LogInformation("Game {Id}: account {AccountId} left", gameId, accountId);
            return BookingOutcome.Done;
        }

        var isCreator = game.CreatedByAccountId == accountId;
        if (!isHost && !isCreator && !canCancelAnyGame) return BookingOutcome.NotAllowed;

        await _games.CancelAsync(gameId, cancellationToken);
        _logger.LogInformation("Game {Id}: cancelled by account {AccountId}", gameId, accountId);

        var hasOpponents = players.Any(player => player.Side == 2);
        if (hasOpponents) await _announcer.AnnounceCancelledGameAsync(game, cancellationToken);
        return BookingOutcome.Done;
    }
}
