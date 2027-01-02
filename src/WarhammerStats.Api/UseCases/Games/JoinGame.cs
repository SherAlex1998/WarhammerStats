using WarhammerStats.Api.Controllers.Requests.Games;
using WarhammerStats.Api.Models.Enums;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Api.Services;
using WarhammerStats.Database.Games;

namespace WarhammerStats.Api.UseCases.Games;

public sealed class JoinGame
{
    private readonly GameRepository _games;
    private readonly BookingRules _rules;
    private readonly PlayerFinder _playerFinder;
    private readonly GameAnnouncer _announcer;
    private readonly ILogger<JoinGame> _logger;

    public JoinGame(
        GameRepository games,
        BookingRules rules,
        PlayerFinder playerFinder,
        GameAnnouncer announcer,
        ILogger<JoinGame> logger)
    {
        _games = games;
        _rules = rules;
        _playerFinder = playerFinder;
        _announcer = announcer;
        _logger = logger;
    }

    public async Task<BookingOutcome> ExecuteAsync(
        long accountId, long gameId, JoinGameRequest request, CancellationToken cancellationToken)
    {
        var game = await _games.FindActiveAsync(gameId, ClubCalendar.GetToday(), cancellationToken);
        if (game is null) return BookingOutcome.GameNotFound;

        var isDayOpen = await _rules.IsDayOpenAsync(game.GameDate, cancellationToken);
        if (!isDayOpen) return BookingOutcome.DayIsClosed;

        var currentPlayers = await _games.GetPlayersAsync([gameId], cancellationToken);
        var isFull = currentPlayers.Any(player => player.Side == 2);
        if (isFull) return BookingOutcome.GameIsFull;

        var needsPartner = game.OpponentsNeeded == 2;
        var hasPartner = request.Partner is not null;
        if (needsPartner != hasPartner) return BookingOutcome.GameIsWrong;

        var opponents = new List<PlayerRequest> { new() { AccountId = accountId, FactionId = request.FactionId } };
        if (request.Partner is not null) opponents.Add(request.Partner);

        var factionIds = opponents.Select(player => player.FactionId).ToList();
        var areFactionsCorrect = await _rules.AreFactionsCorrectAsync(game.SystemId, factionIds, cancellationToken);
        if (!areFactionsCorrect) return BookingOutcome.GameIsWrong;

        var opponentPlayers = await _playerFinder.FindAsync(opponents, 2, cancellationToken);
        if (opponentPlayers is null) return BookingOutcome.PlayerNotFound;

        var players = currentPlayers.Concat(opponentPlayers).ToList();
        if (GameBooking.HasRepeatedPlayer(players)) return BookingOutcome.PlayerIsRepeated;

        var isJoined = await _games.TryAddOpponentsAsync(gameId, opponentPlayers, cancellationToken);
        if (!isJoined) return BookingOutcome.GameIsFull;

        _logger.LogInformation("Game {Id}: account {AccountId} joined", gameId, accountId);

        await _announcer.AnnounceNewGameAsync(game, cancellationToken);
        return BookingOutcome.Done;
    }
}
